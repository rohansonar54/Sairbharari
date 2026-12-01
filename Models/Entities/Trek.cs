using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SairBharari.Models.Entities
{
    [Table("Trek")]
    public class Trek
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TrekId { get; set; }

        [MaxLength(500)]
        public string? Title { get; set; }

        [MaxLength(500)]
        public string? Location { get; set; }

        public string? Description { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        [MaxLength(200)]
        public string? ImagePath { get; set; }

        public int TrekFees { get; set; }

        public DateTime? CreatedOn { get; set; }

        [MaxLength(500)]
        public string? Slogan { get; set; }

        [MaxLength(500)]
        public string? TrekDetailImagePath { get; set; }

        public string? DetailDescription { get; set; }

        public string? Itinerary { get; set; }

        public string? InclusionsExclusions { get; set; }

        public string? PackingList { get; set; }

        public bool? IsFeatured { get; set; }

        public bool? IsPastEvent { get; set; }

        // Navigation property
        public virtual ICollection<TrekUser> Users { get; set; } = new List<TrekUser>();
    }
}
