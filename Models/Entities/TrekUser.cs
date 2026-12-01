using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SairBharari.Models.Entities
{
    [Table("Users")]
    public class TrekUser
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }

        public int? TrekId { get; set; }

        [Required]
        [MaxLength(250)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        [MaxLength(250)]
        public string? Address { get; set; }

        public int? Age { get; set; }

        [MaxLength(50)]
        public string? AdharPanNumber { get; set; }

        [MaxLength(1000)]
        public string? AdditionalNote { get; set; }

        public DateTime? CreatedOn { get; set; }

        public int? LastAdminViewedUserId { get; set; }

        // Navigation property
        [ForeignKey("TrekId")]
        public virtual Trek? Trek { get; set; }
    }
}
