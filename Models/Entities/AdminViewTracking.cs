using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SairBharari.Models.Entities
{
    [Table("AdminViewTracking")]
    public class AdminViewTracking
    {
        [Key]
        [MaxLength(50)]
        public string AdminId { get; set; } = string.Empty;

        public int LastViewedUserId { get; set; }

        public DateTime UpdatedOn { get; set; } = DateTime.Now;
    }
}
