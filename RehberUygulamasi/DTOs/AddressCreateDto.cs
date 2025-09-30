using System.ComponentModel; 
using System.ComponentModel.DataAnnotations;

namespace RehberUygulamasi.DTOs
{
    public class AddressCreateDto
    {
        [Required(ErrorMessage = "Şehir zorunludur.")]
        [StringLength(100)]
        [DisplayName("Şehir")] 
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tam adres zorunludur.")]
        [StringLength(250)]
        [DisplayName("Tam Adres")] 
        public string FullAddress { get; set; } = string.Empty;

        public int PersonId { get; set; }
    }
}