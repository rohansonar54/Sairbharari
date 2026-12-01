using Microsoft.EntityFrameworkCore;
using SairBharari.Data;
using SairBharari.Models;
using SairBharari.Models.Entities;

namespace SairBharari.DL
{
    public class TrekDL
    {
        private readonly AppDbContext _context;

        public TrekDL(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TrekModel>> GetTrekListAsync()
        {
            return await _context.Treks
                .AsNoTracking()
                .Where(t => t.IsFeatured == true && t.IsPastEvent != true)
                .OrderBy(t => t.FromDate)
                .Select(t => new TrekModel
                {
                    TrekId = t.TrekId,
                    Title = t.Title,
                    Location = t.Location,
                    Description = t.Description,
                    FromDate = t.FromDate ?? DateTime.MinValue,
                    ToDate = t.ToDate ?? DateTime.MinValue,
                    ImagePath = t.ImagePath,
                    TrekFees = t.TrekFees,
                    CreatedOn = t.CreatedOn ?? DateTime.MinValue,
                    Slogan = t.Slogan,
                    TrekDetailImagePath = t.TrekDetailImagePath,
                    Itinerary = t.Itinerary,
                    InclusionsExclusions = t.InclusionsExclusions,
                    PackingList = t.PackingList,
                    IsFeatured = t.IsFeatured ?? false,
                    IsPastEvent = t.IsPastEvent ?? false
                })
                .ToListAsync();
        }

        public async Task<List<TrekModel>> GetPastTrekListAsync()
        {
            return await _context.Treks
                .AsNoTracking()
                .Where(t => t.IsPastEvent == true)
                .OrderBy(t => t.FromDate)
                .Select(t => new TrekModel
                {
                    TrekId = t.TrekId,
                    Title = t.Title,
                    Location = t.Location,
                    Description = t.Description,
                    FromDate = t.FromDate ?? DateTime.MinValue,
                    ToDate = t.ToDate ?? DateTime.MinValue,
                    ImagePath = t.ImagePath,
                    TrekFees = t.TrekFees,
                    CreatedOn = t.CreatedOn ?? DateTime.MinValue,
                    Slogan = t.Slogan,
                    TrekDetailImagePath = t.TrekDetailImagePath,
                    Itinerary = t.Itinerary,
                    InclusionsExclusions = t.InclusionsExclusions,
                    PackingList = t.PackingList,
                    IsFeatured = t.IsFeatured ?? false,
                    IsPastEvent = t.IsPastEvent ?? false
                })
                .ToListAsync();
        }

        public async Task<List<GalleryModel>> GetGalleryListAsync()
        {
            return await _context.Galleries
                .AsNoTracking()
                .OrderByDescending(g => g.CreatedOn)
                .Select(g => new GalleryModel
                {
                    Id = g.Id,
                    ImagePath = g.ImagePath,
                    Link = g.Link
                })
                .ToListAsync();
        }

        public async Task<TrekModel?> GetTrekByIdAsync(int id)
        {
            return await _context.Treks
                .AsNoTracking()
                .Where(t => t.TrekId == id)
                .Select(t => new TrekModel
                {
                    TrekId = t.TrekId,
                    Title = t.Title,
                    Location = t.Location,
                    Description = t.Description,
                    FromDate = t.FromDate ?? DateTime.MinValue,
                    ToDate = t.ToDate ?? DateTime.MinValue,
                    ImagePath = t.ImagePath,
                    TrekFees = t.TrekFees,
                    CreatedOn = t.CreatedOn ?? DateTime.MinValue,
                    Slogan = t.Slogan,
                    TrekDetailImagePath = t.TrekDetailImagePath,
                    Itinerary = t.Itinerary,
                    InclusionsExclusions = t.InclusionsExclusions,
                    PackingList = t.PackingList,
                    IsFeatured = t.IsFeatured ?? false,
                    IsPastEvent = t.IsPastEvent ?? false
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<GalleryItem>> GetGalleryItemsAsync()
        {
            return await _context.GalleryPages
                .AsNoTracking()
                .OrderByDescending(g => g.CreatedOn)
                .Select(g => new GalleryItem
                {
                    SeqNo = g.SeqNo,
                    ImageUrl = g.ImageUrl,
                    Caption = g.Caption,
                    CreatedOn = g.CreatedOn
                })
                .ToListAsync();
        }

        public async Task<bool> SaveTrekJoinerAsync(JoinTrekModel model)
        {
            var entity = new TrekUser
            {
                TrekId = model.TrekId,
                FullName = model.FullName,
                Email = model.Email ?? string.Empty,
                Phone = model.PhoneNumber,
                Address = model.Address,
                Age = model.Age,
                AdharPanNumber = model.AdharPanNumber,
                AdditionalNote = model.AdditionalNotes,
                CreatedOn = DateTime.Now
            };

            await _context.Users.AddAsync(entity);
            int rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }

        public async Task<bool> SaveContactUsAsync(ContactUsModel model)
        {
            var entity = new ContactUs
            {
                Name = model.Name ?? string.Empty,
                EmailAddress = model.EmailAddress ?? string.Empty,
                PhoneNumber = model.PhoneNumber,
                Website = model.Website,
                Query = model.Query ?? string.Empty,
                CreatedAt = DateTime.Now
            };

            await _context.ContactUs.AddAsync(entity);
            int rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }

        public async Task<List<TrailLeader>> GetActiveTrailLeadersAsync()
        {
            return await _context.TrailLeaders
                .AsNoTracking()
                .Where(l => l.IsActive)
                .OrderBy(l => l.DisplayOrder)
                .ThenBy(l => l.LeaderId)
                .ToListAsync();
        }

        public async Task<List<BannerSlide>> GetActiveBannerSlidesAsync()
        {
            return await _context.BannerSlides
                .AsNoTracking()
                .Where(s => s.IsActive)
                .OrderBy(s => s.DisplayOrder)
                .ThenBy(s => s.SlideId)
                .ToListAsync();
        }
    }
}
