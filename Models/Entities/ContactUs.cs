using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SairBharari.Models.Entities
{
    [Table("ContactUs")]
    public class ContactUs
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ContactId { get; set; }

        [MaxLength(100)]
        public string? Name { get; set; }

        [MaxLength(150)]
        public string? EmailAddress { get; set; }

        [MaxLength(20)]
        public string? PhoneNumber { get; set; }

        [MaxLength(200)]
        public string? Website { get; set; }

        public string? Query { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}
