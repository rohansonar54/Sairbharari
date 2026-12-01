using SkiaSharp;
using System.IO;

namespace SairBharari.Utility
{
    public static class ImageProcessor
    {
        // Standard sizes for different image types
        public static readonly ImageSize MainTrekSize = new ImageSize { Width = 800, Height = 600 };
        public static readonly ImageSize TrekDetailSize = new ImageSize { Width = 1200, Height = 800 };
        public static readonly ImageSize GalleryPageSize = new ImageSize { Width = 1920, Height = 1080 };
        public static readonly ImageSize GallerySize = new ImageSize { Width = 600, Height = 400 };
        public static readonly ImageSize LeaderSize = new ImageSize { Width = 500, Height = 500 };

        public class ImageSize
        {
            public int Width { get; set; }
            public int Height { get; set; }
        }

        public static Task<byte[]> ResizeImageAsync(Stream imageStream, ImageSize targetSize)
        {
            return Task.Run(() =>
            {
                using var inputStream = new SKManagedStream(imageStream);
                using var original = SKBitmap.Decode(inputStream);
                if (original == null)
                    throw new ArgumentException("Invalid image file");

                // Calculate new dimensions while maintaining aspect ratio
                var newSize = CalculateDimensions(original.Width, original.Height, targetSize.Width, targetSize.Height);

                using var resized = original.Resize(new SKImageInfo(newSize.Width, newSize.Height), SKSamplingOptions.Default);
                using var image = SKImage.FromBitmap(resized);
                using var data = image.Encode(SKEncodedImageFormat.Jpeg, 85);
                return data.ToArray();
            });
        }

        public static async Task<string?> ResizeAndSaveImageAsync(IFormFile imageFile, string uploadsFolder, string fileName, ImageSize targetSize)
        {
            if (imageFile == null || imageFile.Length == 0)
                return null;

            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var input = imageFile.OpenReadStream())
            {
                var resizedImageData = await ResizeImageAsync(input, targetSize);

                Directory.CreateDirectory(uploadsFolder);
                
                await File.WriteAllBytesAsync(filePath, resizedImageData);
            }

            return fileName;
        }

        private static (int Width, int Height) CalculateDimensions(int originalWidth, int originalHeight, int maxWidth, int maxHeight)
        {
            if (originalWidth <= maxWidth && originalHeight <= maxHeight)
                return (originalWidth, originalHeight);

            float widthRatio = (float)maxWidth / originalWidth;
            float heightRatio = (float)maxHeight / originalHeight;
            float ratio = Math.Min(widthRatio, heightRatio);

            int newWidth = (int)(originalWidth * ratio);
            int newHeight = (int)(originalHeight * ratio);

            return (newWidth, newHeight);
        }

        public static void DeletePhysicalImage(IWebHostEnvironment? env, string? relativePath)
        {
            if (env == null || string.IsNullOrWhiteSpace(relativePath)) return;

            var fileName = Path.GetFileName(relativePath);
            if (string.IsNullOrWhiteSpace(fileName)) return;

            // Never delete core static template assets
            var protectedFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "trail.jpg", "banner.jpg", "banner-2.jpg", "footer-logo.png",
                "brand-logo.png", "placeholder.jpg", "about.jpg"
            };

            if (protectedFiles.Contains(fileName)) return;

            try
            {
                var cleanPath = relativePath.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar);
                var fullPath = Path.Combine(env.WebRootPath, cleanPath);

                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
            }
            catch
            {
                // Silently ignore file deletion failures so user workflows are not interrupted
            }
        }
    }
}