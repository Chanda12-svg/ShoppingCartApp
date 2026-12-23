using System.ComponentModel.DataAnnotations;

namespace ShoppingCartApp.Models
{
    public class Order
    {
        [Required, StringLength(100)]
        [Display(Name = "Full Name")]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, Phone]
        public string Phone { get; set; }

        [Required, StringLength(500)]
        public string Address { get; set; }

        [Required, StringLength(100)]
        public string City { get; set; }

        [Required, StringLength(20)]
        public string ZipCode { get; set; }
    }
}