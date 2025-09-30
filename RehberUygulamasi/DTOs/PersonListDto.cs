namespace RehberUygulamasi.DTOs
{
    public class PersonListDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? FirstPhoneNumber { get; set; }
        public string Email { get; set; } = string.Empty;

        public string? FirstAddressCity { get; set; }
    }
}