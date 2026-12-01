using System.ComponentModel.DataAnnotations;

namespace SairBharari.Models
{
   
    public class TrekModel
    {
        public int TrekId { get; set; }
    
        [Required]
        public string? Title { get; set; }
    
        [Required]
        public string? Location { get; set; }
    
        [Required]
        public string? Description { get; set; }
    
        [Required]
        public DateTime FromDate { get; set; }
    
        [Required]
        public DateTime ToDate { get; set; }
    
        [Required]
        public string? ImagePath { get; set; }
    
        [Required]
        public int TrekFees { get; set; }
    
        public DateTime CreatedOn { get; set; }
    
        public string? Slogan { get; set; }
        public bool IsFeatured { get; set; }
        public string? TrekDetailImagePath { get; set; }
        public string? Itinerary { get; set; }
        public string? InclusionsExclusions { get; set; }
        public string? PackingList { get; set; }
        
        public bool IsPastEvent { get; set; }
    
    }

  
    public class GalleryModel
    {
        public int Id { get; set; }
        public string? ImagePath { get; set; } = string.Empty; // e.g., "/images/MainTrek/harishchandra.jpg"
        public string? Link { get; set; } // optional, e.g., Instagram URL
    }

    public class HomePageViewModel
    {
        public List<TrekModel>? Treks { get; set; }
        public List<GalleryModel>? GalleryImages { get; set; }
        public List<TrekModel>? PastTreks { get; set; }
        public List<SairBharari.Models.Entities.BannerSlide>? BannerSlides { get; set; }
    }

    public class JoinTrekModel
    {
        public int TrekId { get; set; }
        public string FullName { get; set; } = "";
        public string? Email { get; set; }
        public string PhoneNumber { get; set; } = "";
        public string Address { get; set; } = "";
        public int Age { get; set; }
        public string AdharPanNumber { get; set; } = "";
        public string? AdditionalNotes { get; set; }
    }

 
        public class ContactUsModel
        {
            [Required(ErrorMessage = "Name is required")]
            public string? Name { get; set; }

       //     [Required(ErrorMessage = "Email address is required")]
        //    [EmailAddress(ErrorMessage = "Invalid email format")]
            public string? EmailAddress { get; set; }

          //  [Phone(ErrorMessage = "Invalid phone number")]
            public string? PhoneNumber { get; set; } 

         //   [Url(ErrorMessage = "Invalid website URL")]
            public string? Website { get; set; } 

            [Required(ErrorMessage = "Please enter your query")]
            public string? Query { get; set; }
        }

    public class GalleryItem
    {
        public int SeqNo { get; set; }
        public string? ImageUrl { get; set; }
        [Required(ErrorMessage = "Caption is required")]
        public string? Caption { get; set; }
        public DateTime CreatedOn { get; set; }
    }

    public class LoginViewModel
    {
        [Required]
        public string? Username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string? Password { get; set; }
    }

}
