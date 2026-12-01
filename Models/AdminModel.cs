namespace SairBharari.Models
{
    public class TrekUserModel
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public int Age { get; set; }
        public string AdharPanNumber { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; }
        public string? AdditionalNote { get; set; }
        public int TrekId { get; set; }
    }

    public class AdminDashboardViewModel
    {
        public int TotalTreks { get; set; }
        public int TotalUsers { get; set; }
        public int TotalContacts { get; set; }
        public int TotalGalleryItems { get; set; }
        public int TotalLeaders { get; set; }
    }

    public class ContactAdminModel
    {
        public int ContactId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Website { get; set; }
        public string Query { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class EnrollmentNotification
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public int TrekId { get; set; }
        public DateTime CreatedOn { get; set; }
        public bool IsViewed { get; set; }
    }
}