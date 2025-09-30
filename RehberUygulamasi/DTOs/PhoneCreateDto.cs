using System.ComponentModel; 
using System.ComponentModel.DataAnnotations;

namespace RehberUygulamasi.DTOs
{
    public class PhoneCreateDto
    {
        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [RegularExpression(@"^(05(\d{9}))$", ErrorMessage = "Lütfen 05xxxxxxxxx formatında geçerli bir numara girin.")]
        [DisplayName("Telefon Numarası")] 
        public string Number { get; set; } = string.Empty;

        public int PersonId { get; set; }
    }
}