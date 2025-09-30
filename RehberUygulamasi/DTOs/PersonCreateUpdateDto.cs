using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RehberUygulamasi.DTOs
{
    public class PersonCreateUpdateDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        [DisplayName("Ad")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        [DisplayName("Soyad")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta alanı zorunludur.")]
        [EmailAddress]
        [DisplayName("E-posta Adresi")]
        public string Email { get; set; } = string.Empty;

        // Telefon ve Adres listelerini ekliyoruz
        public List<PhoneInputDto> Phones { get; set; } = new List<PhoneInputDto>();
        public List<AddressInputDto> Addresses { get; set; } = new List<AddressInputDto>();
    }

    public class PhoneInputDto
    {
        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [RegularExpression(@"^(05(\d{9}))$", ErrorMessage = "Lütfen 05xxxxxxxxx formatında geçerli bir numara girin.")]
        public string Number { get; set; } = string.Empty;
    }

    public class AddressInputDto
    {
        [Required(ErrorMessage = "Şehir zorunludur.")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tam adres zorunludur.")]
        public string FullAddress { get; set; } = string.Empty;
    }
}