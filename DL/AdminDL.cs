using Microsoft.EntityFrameworkCore;
using SairBharari.Data;
using SairBharari.Models;
using SairBharari.Models.Entities;

namespace SairBharari.DL
{
    public class AdminDL
    {
        private readonly AppDbContext _context;

        public AdminDL(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TrekModel>> GetAllTreksAsync()
        {
            return await _context.Treks
                .AsNoTracking()
                .OrderByDescending(t => t.CreatedOn)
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

        public async Task<TrekModel?> GetTrekByIdAsync(int trekId)
        {
            return await _context.Treks
                .AsNoTracking()
                .Where(t => t.TrekId == trekId)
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

        public async Task<bool> InsertTrekAsync(TrekModel model)
        {
            try
            {
                var trek = new Trek
                {
                    Title = model.Title,
                    Location = model.Location,
                    Description = model.Description,
                    FromDate = model.FromDate,
                    ToDate = model.ToDate,
                    ImagePath = model.ImagePath,
                    TrekFees = model.TrekFees,
                    CreatedOn = model.CreatedOn == default ? DateTime.Now : model.CreatedOn,
                    Slogan = model.Slogan,
                    TrekDetailImagePath = model.TrekDetailImagePath,
                    Itinerary = model.Itinerary,
                    InclusionsExclusions = model.InclusionsExclusions,
                    PackingList = model.PackingList,
                    IsFeatured = model.IsFeatured,
                    IsPastEvent = model.IsPastEvent
                };

                await _context.Treks.AddAsync(trek);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateTrekAsync(TrekModel model)
        {
            try
            {
                var trek = await _context.Treks.FirstOrDefaultAsync(t => t.TrekId == model.TrekId);
                if (trek == null)
                    return false;

                trek.Title = model.Title;
                trek.Location = model.Location;
                trek.Description = model.Description;
                trek.FromDate = model.FromDate;
                trek.ToDate = model.ToDate;
                trek.ImagePath = model.ImagePath;
                trek.TrekFees = model.TrekFees;
                trek.Slogan = model.Slogan;
                trek.TrekDetailImagePath = model.TrekDetailImagePath;
                trek.Itinerary = model.Itinerary;
                trek.InclusionsExclusions = model.InclusionsExclusions;
                trek.PackingList = model.PackingList;
                trek.IsFeatured = model.IsFeatured;
                trek.IsPastEvent = model.IsPastEvent;

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteTrekAsync(int trekId)
        {
            try
            {
                int rows = await _context.Treks.Where(t => t.TrekId == trekId).ExecuteDeleteAsync();
                return rows > 0;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<TrekUserModel>> GetUsersByTrekAsync(int trekId)
        {
            return await _context.Users
                .AsNoTracking()
                .Where(u => u.TrekId == trekId)
                .OrderByDescending(u => u.CreatedOn)
                .Select(u => new TrekUserModel
                {
                    UserId = u.UserId,
                    FullName = u.FullName,
                    Email = u.Email,
                    Phone = u.Phone ?? string.Empty,
                    Address = u.Address ?? string.Empty,
                    Age = u.Age ?? 0,
                    AdharPanNumber = u.AdharPanNumber ?? string.Empty,
                    CreatedOn = u.CreatedOn ?? DateTime.MinValue,
                    AdditionalNote = u.AdditionalNote,
                    TrekId = u.TrekId ?? 0
                })
                .ToListAsync();
        }

        public async Task<List<GalleryModel>> GetGalleryAsync()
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

        public async Task<bool> InsertGalleryAsync(GalleryModel model)
        {
            try
            {
                var gallery = new Gallery
                {
                    ImagePath = model.ImagePath,
                    Link = model.Link,
                    CreatedOn = DateTime.Now
                };

                await _context.Galleries.AddAsync(gallery);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateGalleryAsync(GalleryModel model)
        {
            try
            {
                var gallery = await _context.Galleries.FirstOrDefaultAsync(g => g.Id == model.Id);
                if (gallery == null)
                    return false;

                gallery.ImagePath = model.ImagePath;
                gallery.Link = model.Link;

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteGalleryAsync(int id)
        {
            try
            {
                int rows = await _context.Galleries.Where(g => g.Id == id).ExecuteDeleteAsync();
                return rows > 0;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<GalleryItem>> GetGalleryPageAsync()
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

        public async Task<bool> InsertGalleryPageAsync(GalleryItem model)
        {
            try
            {
                var galleryPage = new GalleryPage
                {
                    ImageUrl = model.ImageUrl ?? string.Empty,
                    Caption = model.Caption ?? string.Empty,
                    CreatedOn = model.CreatedOn == default ? DateTime.Now : model.CreatedOn
                };

                await _context.GalleryPages.AddAsync(galleryPage);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateGalleryPageAsync(GalleryItem model)
        {
            try
            {
                var galleryPage = await _context.GalleryPages.FirstOrDefaultAsync(g => g.SeqNo == model.SeqNo);
                if (galleryPage == null)
                    return false;

                galleryPage.ImageUrl = model.ImageUrl ?? string.Empty;
                galleryPage.Caption = model.Caption ?? string.Empty;

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteGalleryPageAsync(int seqNo)
        {
            try
            {
                int rows = await _context.GalleryPages.Where(g => g.SeqNo == seqNo).ExecuteDeleteAsync();
                return rows > 0;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<ContactAdminModel>> GetContactsAsync()
        {
            return await _context.ContactUs
                .AsNoTracking()
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new ContactAdminModel
                {
                    ContactId = c.ContactId,
                    Name = c.Name ?? string.Empty,
                    EmailAddress = c.EmailAddress ?? string.Empty,
                    PhoneNumber = c.PhoneNumber,
                    Website = c.Website,
                    Query = c.Query ?? string.Empty,
                    CreatedAt = c.CreatedAt ?? DateTime.MinValue
                })
                .ToListAsync();
        }

        public async Task<ContactAdminModel?> GetContactByIdAsync(int contactId)
        {
            return await _context.ContactUs
                .AsNoTracking()
                .Where(c => c.ContactId == contactId)
                .Select(c => new ContactAdminModel
                {
                    ContactId = c.ContactId,
                    Name = c.Name ?? string.Empty,
                    EmailAddress = c.EmailAddress ?? string.Empty,
                    PhoneNumber = c.PhoneNumber,
                    Website = c.Website,
                    Query = c.Query ?? string.Empty,
                    CreatedAt = c.CreatedAt ?? DateTime.MinValue
                })
                .FirstOrDefaultAsync();
        }

        public async Task<AdminDashboardViewModel> GetDashboardSummaryAsync()
        {
            return new AdminDashboardViewModel
            {
                TotalTreks = await _context.Treks.CountAsync(),
                TotalUsers = await _context.Users.CountAsync(),
                TotalContacts = await _context.ContactUs.CountAsync(),
                TotalGalleryItems = await _context.Galleries.CountAsync(),
                TotalLeaders = await _context.TrailLeaders.CountAsync()
            };
        }

        public async Task<int> GetNewEnrollmentsCountAsync(int lastViewedUserId)
        {
            return await _context.Users.CountAsync(u => u.UserId > lastViewedUserId);
        }

        public async Task<List<EnrollmentNotification>> GetUnviewedEnrollmentsAsync(int lastViewedUserId)
        {
            return await _context.Users
                .AsNoTracking()
                .Where(u => u.UserId > lastViewedUserId)
                .OrderByDescending(u => u.CreatedOn)
                .Select(u => new EnrollmentNotification
                {
                    UserId = u.UserId,
                    FullName = u.FullName,
                    Email = u.Email,
                    Phone = u.Phone,
                    TrekId = u.TrekId ?? 0,
                    CreatedOn = u.CreatedOn ?? DateTime.MinValue,
                    IsViewed = false
                })
                .ToListAsync();
        }

        public async Task<int> GetLastViewedUserIdAsync(string adminId)
        {
            var tracking = await _context.AdminViewTrackings.FirstOrDefaultAsync(a => a.AdminId == adminId);
            if (tracking == null)
            {
                tracking = new AdminViewTracking
                {
                    AdminId = adminId,
                    LastViewedUserId = 0,
                    UpdatedOn = DateTime.Now
                };
                await _context.AdminViewTrackings.AddAsync(tracking);
                await _context.SaveChangesAsync();
                return 0;
            }

            return tracking.LastViewedUserId;
        }

        public async Task<bool> UpdateLastViewedUserIdAsync(string adminId, int lastViewedUserId)
        {
            try
            {
                var tracking = await _context.AdminViewTrackings.FirstOrDefaultAsync(a => a.AdminId == adminId);
                if (tracking == null)
                {
                    tracking = new AdminViewTracking
                    {
                        AdminId = adminId,
                        LastViewedUserId = lastViewedUserId,
                        UpdatedOn = DateTime.Now
                    };
                    await _context.AdminViewTrackings.AddAsync(tracking);
                }
                else
                {
                    tracking.LastViewedUserId = lastViewedUserId;
                    tracking.UpdatedOn = DateTime.Now;
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        #region Trail Leaders Management

        public async Task<List<TrailLeader>> GetAllTrailLeadersAsync()
        {
            return await _context.TrailLeaders
                .AsNoTracking()
                .OrderBy(l => l.DisplayOrder)
                .ThenBy(l => l.LeaderId)
                .ToListAsync();
        }

        public async Task<TrailLeader?> GetTrailLeaderByIdAsync(int id)
        {
            return await _context.TrailLeaders.FindAsync(id);
        }

        public async Task<bool> AddTrailLeaderAsync(TrailLeader leader)
        {
            leader.CreatedOn = DateTime.Now;
            await _context.TrailLeaders.AddAsync(leader);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateTrailLeaderAsync(TrailLeader leader)
        {
            var existing = await _context.TrailLeaders.FindAsync(leader.LeaderId);
            if (existing == null) return false;

            existing.FullName = leader.FullName;
            existing.Role = leader.Role;
            existing.Bio = leader.Bio;
            if (!string.IsNullOrWhiteSpace(leader.ImagePath))
            {
                existing.ImagePath = leader.ImagePath;
            }
            existing.DisplayOrder = leader.DisplayOrder;
            existing.IsActive = leader.IsActive;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteTrailLeaderAsync(int id)
        {
            var existing = await _context.TrailLeaders.FindAsync(id);
            if (existing == null) return false;

            _context.TrailLeaders.Remove(existing);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ToggleTrailLeaderStatusAsync(int id)
        {
            var existing = await _context.TrailLeaders.FindAsync(id);
            if (existing == null) return false;

            existing.IsActive = !existing.IsActive;
            return await _context.SaveChangesAsync() > 0;
        }

        #endregion

        #region Banner Slides Management

        public async Task<List<BannerSlide>> GetAllBannerSlidesAsync()
        {
            return await _context.BannerSlides
                .AsNoTracking()
                .OrderBy(s => s.DisplayOrder)
                .ThenBy(s => s.SlideId)
                .ToListAsync();
        }

        public async Task<BannerSlide?> GetBannerSlideByIdAsync(int id)
        {
            return await _context.BannerSlides.FindAsync(id);
        }

        public async Task<bool> AddBannerSlideAsync(BannerSlide slide)
        {
            slide.CreatedOn = DateTime.Now;
            await _context.BannerSlides.AddAsync(slide);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateBannerSlideAsync(BannerSlide slide)
        {
            var existing = await _context.BannerSlides.FindAsync(slide.SlideId);
            if (existing == null) return false;

            existing.PrimaryHeading = slide.PrimaryHeading;
            existing.HighlightedHeading = slide.HighlightedHeading;
            existing.Subheading = slide.Subheading;
            existing.DisplayOrder = slide.DisplayOrder;
            existing.IsActive = slide.IsActive;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteBannerSlideAsync(int id)
        {
            var existing = await _context.BannerSlides.FindAsync(id);
            if (existing == null) return false;

            _context.BannerSlides.Remove(existing);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ToggleBannerSlideStatusAsync(int id)
        {
            var existing = await _context.BannerSlides.FindAsync(id);
            if (existing == null) return false;

            existing.IsActive = !existing.IsActive;
            return await _context.SaveChangesAsync() > 0;
        }

        #endregion
    }
}
