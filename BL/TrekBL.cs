using SairBharari.DL;
using SairBharari.Models;
using SairBharari.Models.Entities;

namespace SairBharari.BL
{
    public class TrekBL
    {
        private readonly TrekDL _trekDL;

        public TrekBL(TrekDL trekDL)
        {
            _trekDL = trekDL;
        }

        public async Task<List<TrekModel>> GetTrekListAsync()
        {
            return await _trekDL.GetTrekListAsync();
        }

        public async Task<List<TrekModel>> GetPastTrekListAsync()
        {
            return await _trekDL.GetPastTrekListAsync();
        }

        public async Task<List<GalleryModel>> GetGalleryListAsync()
        {
            return await _trekDL.GetGalleryListAsync();
        }

        public async Task<TrekModel?> GetTrekByIdAsync(int id)
        {
            return await _trekDL.GetTrekByIdAsync(id);
        }

        public async Task<List<GalleryItem>> GetGalleryByIdAsync()
        {
            return await _trekDL.GetGalleryItemsAsync();
        }

        public async Task<bool> SaveTrekJoinerAsync(JoinTrekModel model)
        {
            return await _trekDL.SaveTrekJoinerAsync(model);
        }

        public async Task<bool> SaveContactUsAsync(ContactUsModel model)
        {
            return await _trekDL.SaveContactUsAsync(model);
        }

        public async Task<List<TrailLeader>> GetActiveTrailLeadersAsync()
        {
            return await _trekDL.GetActiveTrailLeadersAsync();
        }

        public async Task<List<BannerSlide>> GetActiveBannerSlidesAsync()
        {
            return await _trekDL.GetActiveBannerSlidesAsync();
        }
    }
}
