using System.ComponentModel.DataAnnotations;
using System.Net;

namespace RehberUygulamasi.Models
{
    public class Person
    {
        public Person()
        {
            // Non-nullable uyarılarını engellemek için başlangıç değerleri atıyoruz
            FirstName = string.Empty;
            LastName = string.Empty;
            Email = string.Empty;
            Phones = new List<Phone>();
            Addresses = new List<Address>();
        }

        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        // Navigation Properties
        public ICollection<Phone> Phones { get; set; }
        public ICollection<Address> Addresses { get; set; }
    }
}