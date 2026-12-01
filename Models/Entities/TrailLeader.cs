using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SairBharari.Models.Entities
{
    [Table("TrailLeaders")]
    public class TrailLeader
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LeaderId { get; set; }

        [Required(ErrorMessage = "Leader Name is required")]
        [StringLength(150)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role is required")]
        [StringLength(150)]
        [Display(Name = "Role / Title")]
        public string Role { get; set; } = string.Empty;

        [Display(Name = "Short Biography")]
        public string? Bio { get; set; }

        [StringLength(500)]
        [Display(Name = "Profile Photo")]
        public string? ImagePath { get; set; }

        [Display(Name = "Display Order")]
        public int DisplayOrder { get; set; } = 0;

        [Display(Name = "Active Status")]
        public bool IsActive { get; set; } = true;

        public DateTime CreatedOn { get; set; } = DateTime.Now;
    }
}
