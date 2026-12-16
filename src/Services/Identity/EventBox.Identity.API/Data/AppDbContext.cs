using EventBox.Identity.API.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EventBox.Identity.API.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Sistem açıldığında hazır bulunacak temel roller (Data Seeding)
            builder.Entity<IdentityRole>().HasData(
    new IdentityRole
    {
        Id = "1a2b3c4d-1111-2222-3333-444455556666",
        Name = "Admin",
        NormalizedName = "ADMIN",
        ConcurrencyStamp = "11111111-1111-1111-1111-111111111111"
    },
    new IdentityRole
    {
        Id = "9z8y7x6w-7777-8888-9999-000011112222",
        Name = "User",
        NormalizedName = "USER",
        ConcurrencyStamp = "22222222-2222-2222-2222-222222222222"
    }
);
        }
    }
}
