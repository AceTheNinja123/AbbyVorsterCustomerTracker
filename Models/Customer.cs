using System.ComponentModel.DataAnnotations;

namespace AbbyVorsterCustomerTracker.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Customer name is required.")]
        [StringLength(200, ErrorMessage = "Customer name cannot exceed 200 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Customer address is required.")]
        [StringLength(500, ErrorMessage = "Customer address cannot exceed 500 characters.")]
        public string Address { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Telephone number is not valid.")]
        [StringLength(50, ErrorMessage = "Telephone number cannot exceed 50 characters.")]
        public string? TelephoneNumber { get; set; }

        [StringLength(200, ErrorMessage = "Contact person name cannot exceed 200 characters.")]
        public string? ContactPersonName { get; set; }

        [EmailAddress(ErrorMessage = "Contact person email must be a valid email address.")]
        [StringLength(200, ErrorMessage = "Contact person email cannot exceed 200 characters.")]
        public string? ContactPersonEmail { get; set; }

        [StringLength(100, ErrorMessage = "VAT Number cannot exceed 100 characters.")]
        public string? VatNumber { get; set; }
    }
}
