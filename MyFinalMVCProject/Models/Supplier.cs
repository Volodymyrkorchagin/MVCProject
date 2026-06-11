using System.ComponentModel.DataAnnotations;

namespace MyFinalMVCProject.Models
{
    public class Supplier
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string City { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }

        public List<Stationery>? Stationeries { get; set; }
    }
}
