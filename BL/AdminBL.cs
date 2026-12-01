using SairBharari.DL;
using SairBharari.Models;
using SairBharari.Models.Entities;

namespace SairBharari.BL
{
    public class AdminBL
    {
        private readonly AdminDL _adminDL;

        public AdminBL(AdminDL adminDL)
        {
            _adminDL = adminDL;
        }

        public Task<List<TrekModel>> GetAllTreksAsync()
        {
            return _adminDL.GetAllTreksAsync();
        }

        public Task<TrekModel?> GetTrekByIdAsync(int trekId)
        {
            return _adminDL.GetTrekByIdAsync(trekId);
        }

        public Task<bool> CreateTrekAsync(TrekModel model)
        {
            return _adminDL.InsertTrekAsync(model);
        }

        public Task<bool> UpdateTrekAsync(TrekModel model)
        {
            return _adminDL.UpdateTrekAsync(model);
        }

        public Task<bool> DeleteTrekAsync(int trekId)
        {
            return _adminDL.DeleteTrekAsync(trekId);
        }

        public Task<List<TrekUserModel>> GetUsersByTrekAsync(int trekId)
        {
            return _adminDL.GetUsersByTrekAsync(trekId);
        }

        public Task<List<GalleryModel>> GetGalleryAsync()
        {
            return _adminDL.GetGalleryAsync();
        }

        public Task<bool> CreateGalleryAsync(GalleryModel model)
        {
            return _adminDL.InsertGalleryAsync(model);
        }

        public Task<bool> UpdateGalleryAsync(GalleryModel model)
        {
            return _adminDL.UpdateGalleryAsync(model);
        }

        public Task<bool> DeleteGalleryAsync(int id)
        {
            return _adminDL.DeleteGalleryAsync(id);
        }

        public Task<List<GalleryItem>> GetGalleryPageAsync()
        {
            return _adminDL.GetGalleryPageAsync();
        }

        public Task<bool> CreateGalleryPageAsync(GalleryItem model)
        {
            return _adminDL.InsertGalleryPageAsync(model);
        }

        public Task<bool> UpdateGalleryPageAsync(GalleryItem model)
        {
            return _adminDL.UpdateGalleryPageAsync(model);
        }

        public Task<bool> DeleteGalleryPageAsync(int seqNo)
        {
            return _adminDL.DeleteGalleryPageAsync(seqNo);
        }

        public Task<List<ContactAdminModel>> GetContactsAsync()
        {
            return _adminDL.GetContactsAsync();
        }

        public Task<ContactAdminModel?> GetContactByIdAsync(int contactId)
        {
            return _adminDL.GetContactByIdAsync(contactId);
        }

        public Task<AdminDashboardViewModel> GetDashboardSummaryAsync()
        {
            return _adminDL.GetDashboardSummaryAsync();
        }

        public Task<int> GetNewEnrollmentsCountAsync(int lastViewedUserId)
        {
            return _adminDL.GetNewEnrollmentsCountAsync(lastViewedUserId);
        }

        public Task<List<EnrollmentNotification>> GetUnviewedEnrollmentsAsync(int lastViewedUserId)
        {
            return _adminDL.GetUnviewedEnrollmentsAsync(lastViewedUserId);
        }

        public Task<int> GetLastViewedUserIdAsync(string adminId)
        {
            return _adminDL.GetLastViewedUserIdAsync(adminId);
        }

        public Task<bool> UpdateLastViewedUserIdAsync(string adminId, int lastViewedUserId)
        {
            return _adminDL.UpdateLastViewedUserIdAsync(adminId, lastViewedUserId);
        }

        #region Trail Leaders

        public Task<List<TrailLeader>> GetAllTrailLeadersAsync()
        {
            return _adminDL.GetAllTrailLeadersAsync();
        }

        public Task<TrailLeader?> GetTrailLeaderByIdAsync(int id)
        {
            return _adminDL.GetTrailLeaderByIdAsync(id);
        }

        public Task<bool> CreateTrailLeaderAsync(TrailLeader leader)
        {
            return _adminDL.AddTrailLeaderAsync(leader);
        }

        public Task<bool> UpdateTrailLeaderAsync(TrailLeader leader)
        {
            return _adminDL.UpdateTrailLeaderAsync(leader);
        }

        public Task<bool> DeleteTrailLeaderAsync(int id)
        {
            return _adminDL.DeleteTrailLeaderAsync(id);
        }

        public Task<bool> ToggleTrailLeaderStatusAsync(int id)
        {
            return _adminDL.ToggleTrailLeaderStatusAsync(id);
        }

        #endregion

        #region Banner Slides

        public Task<List<BannerSlide>> GetAllBannerSlidesAsync()
        {
            return _adminDL.GetAllBannerSlidesAsync();
        }

        public Task<BannerSlide?> GetBannerSlideByIdAsync(int id)
        {
            return _adminDL.GetBannerSlideByIdAsync(id);
        }

        public Task<bool> CreateBannerSlideAsync(BannerSlide slide)
        {
            return _adminDL.AddBannerSlideAsync(slide);
        }

        public Task<bool> UpdateBannerSlideAsync(BannerSlide slide)
        {
            return _adminDL.UpdateBannerSlideAsync(slide);
        }

        public Task<bool> DeleteBannerSlideAsync(int id)
        {
            return _adminDL.DeleteBannerSlideAsync(id);
        }

        public Task<bool> ToggleBannerSlideStatusAsync(int id)
        {
            return _adminDL.ToggleBannerSlideStatusAsync(id);
        }

        #endregion
    }
}