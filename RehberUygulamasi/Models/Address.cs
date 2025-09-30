using System.ComponentModel.DataAnnotations;

namespace RehberUygulamasi.Models
{
    public class Address
    {
        public Address()
        {
            City = string.Empty;
            FullAddress = string.Empty;
        }

        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string City { get; set; }

        [Required]
        [StringLength(250)]
        public string FullAddress { get; set; }

        // Foreign Key
        public int PersonId { get; set; }
        public Person? Person { get; set; }
    }
}