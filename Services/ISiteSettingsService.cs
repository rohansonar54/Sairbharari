using System.Text.RegularExpressions;
using SairBharari.Models;

namespace SairBharari.Services
{
    public interface ISiteSettingsService
    {
        SiteSettingsModel GetSettings();
        Task SaveSettingsAsync(SiteSettingsModel settings);
        string GetContactNumber();
        string GetCleanPhone();
        string GetCleanWhatsAppNumber();
        string GetWhatsAppUrl(string? message = null);
        string GetEmailAddress();
        string GetLocation();
    }
}
