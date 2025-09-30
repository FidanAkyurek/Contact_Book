namespace RehberUygulamasi.DTOs
{
    // Bu dosyanın içinde 3 tane class olacak
    public class PersonDetailDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public List<PhoneDto> Phones { get; set; } = new List<PhoneDto>();
        public List<AddressDto> Addresses { get; set; } = new List<AddressDto>();
    }

    public class PhoneDto
    {
        public int Id { get; set; }
        public string Number { get; set; } = string.Empty;
    }

    public class AddressDto
    {
        public int Id { get; set; }
        public string City { get; set; } = string.Empty;
        public string FullAddress { get; set; } = string.Empty;
    }
}