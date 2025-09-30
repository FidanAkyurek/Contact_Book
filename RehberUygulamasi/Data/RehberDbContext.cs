using Microsoft.EntityFrameworkCore;
using RehberUygulamasi.Models;


namespace RehberUygulamasi.Data
{
    public class RehberDbContext : DbContext
    {
        public RehberDbContext(DbContextOptions<RehberDbContext> options) : base(options) { }

        public DbSet<Person> Persons { get; set; }
        public DbSet<Phone> Phones { get; set; }
        public DbSet<Address> Addresses { get; set; }


    }
}
