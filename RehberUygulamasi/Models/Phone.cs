using System.ComponentModel.DataAnnotations;

namespace RehberUygulamasi.Models
{
    public class Phone
    {
        public Phone()
        {
            Number = string.Empty;
        }

        [Key]
        public int Id { get; set; }

        [Required]
        public string Number { get; set; }

        // Foreign Key
        public int PersonId { get; set; }
        public Person? Person { get; set; }
    }
}