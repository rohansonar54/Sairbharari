using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SairBharari.Models.Entities
{
    [Table("BannerSlides")]
    public class BannerSlide
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SlideId { get; set; }

        [Required(ErrorMessage = "Main Heading text is required")]
        [StringLength(150)]
        [Display(Name = "Main Heading (Dark Text)")]
        public string PrimaryHeading { get; set; } = string.Empty;

        [StringLength(150)]
        [Display(Name = "Highlighted Word (Orange Text)")]
        public string? HighlightedHeading { get; set; }

        [StringLength(250)]
        [Display(Name = "Subheading / Tagline")]
        public string? Subheading { get; set; }

        [Display(Name = "Display Order")]
        public int DisplayOrder { get; set; } = 1;

        [Display(Name = "Active Status")]
        public bool IsActive { get; set; } = true;

        public DateTime CreatedOn { get; set; } = DateTime.Now;
    }
}
