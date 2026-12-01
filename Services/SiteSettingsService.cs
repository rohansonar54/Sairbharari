using System.Text.Json;
using System.Text.RegularExpressions;
using SairBharari.Models;

namespace SairBharari.Services
{
    public class SiteSettingsService : ISiteSettingsService
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly string _settingsFilePath;
        private SiteSettingsModel _cachedSettings;
        private readonly object _lock = new object();

        public SiteSettingsService(IWebHostEnvironment env, IConfiguration configuration)
        {
            _env = env;
            _configuration = configuration;
            
            var dataDir = Path.Combine(_env.ContentRootPath, "App_Data");
            if (!Directory.Exists(dataDir))
            {
                Directory.CreateDirectory(dataDir);
            }
            _settingsFilePath = Path.Combine(dataDir, "sitesettings.json");

            _cachedSettings = LoadSettings();
        }

        private SiteSettingsModel LoadSettings()
        {
            try
            {
                if (File.Exists(_settingsFilePath))
                {
                    var json = File.ReadAllText(_settingsFilePath);
                    var settings = JsonSerializer.Deserialize<SiteSettingsModel>(json);
                    if (settings != null)
                    {
                        return settings;
                    }
                }
            }
            catch
            {
                // Fallback if read fails
            }

            // Defaults from configuration or built-in
            var configWa = _configuration["AppSettings:WhatsAppNumber"] ?? "919762861286";
            return new SiteSettingsModel
            {
                ContactNumber = "+91 97628 61286",
                WhatsAppNumber = configWa,
                EmailAddress = "sairbharari@gmail.com",
                Location = "Maharashtra, India",
                Tagline = "सैर भरारी - निसर्गाच्या सान्निध्यात."
            };
        }

        public SiteSettingsModel GetSettings()
        {
            lock (_lock)
            {
                return new SiteSettingsModel
                {
                    ContactNumber = _cachedSettings.ContactNumber,
                    WhatsAppNumber = _cachedSettings.WhatsAppNumber,
                    EmailAddress = _cachedSettings.EmailAddress,
                    Location = _cachedSettings.Location,
                    InstagramUrl = _cachedSettings.InstagramUrl,
                    FacebookUrl = _cachedSettings.FacebookUrl,
                    Tagline = _cachedSettings.Tagline
                };
            }
        }

        public async Task SaveSettingsAsync(SiteSettingsModel settings)
        {
            if (settings == null) throw new ArgumentNullException(nameof(settings));

            // Normalize values
            if (string.IsNullOrWhiteSpace(settings.WhatsAppNumber) && !string.IsNullOrWhiteSpace(settings.ContactNumber))
            {
                settings.WhatsAppNumber = CleanDigitsOnly(settings.ContactNumber);
            }

            lock (_lock)
            {
                _cachedSettings = settings;
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(settings, options);
            await File.WriteAllTextAsync(_settingsFilePath, json);
        }

        public string GetContactNumber()
        {
            var settings = GetSettings();
            return !string.IsNullOrWhiteSpace(settings.ContactNumber) ? settings.ContactNumber : "+91 97628 61286";
        }

        public string GetCleanPhone()
        {
            var raw = GetContactNumber();
            return Regex.Replace(raw, @"[^\d+]", "");
        }

        public string GetCleanWhatsAppNumber()
        {
            var settings = GetSettings();
            string target = !string.IsNullOrWhiteSpace(settings.WhatsAppNumber)
                ? settings.WhatsAppNumber
                : settings.ContactNumber;

            string digits = CleanDigitsOnly(target);
            if (string.IsNullOrEmpty(digits))
            {
                return "919762861286";
            }

            // If 10 digits (typical Indian mobile without country code), prepend 91
            if (digits.Length == 10)
            {
                digits = "91" + digits;
            }
            return digits;
        }

        public string GetWhatsAppUrl(string? message = null)
        {
            var cleanNumber = GetCleanWhatsAppNumber();
            if (string.IsNullOrWhiteSpace(message))
            {
                return $"https://wa.me/{cleanNumber}";
            }
            return $"https://wa.me/{cleanNumber}?text={Uri.EscapeDataString(message)}";
        }

        public string GetEmailAddress()
        {
            var settings = GetSettings();
            return !string.IsNullOrWhiteSpace(settings.EmailAddress) ? settings.EmailAddress : "sairbharari@gmail.com";
        }

        public string GetLocation()
        {
            var settings = GetSettings();
            return !string.IsNullOrWhiteSpace(settings.Location) ? settings.Location : "Maharashtra, India";
        }

        private static string CleanDigitsOnly(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            return Regex.Replace(input, @"\D", "");
        }
    }
}
