using GrowToLand.Web.Models.Entities;
using GrowToLand.Web.Models.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace GrowToLand.Web.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Identity Tables
        // AspNetUsers
        // AspNetRoles
        // AspNetUserRoles
        // ...

        // Application Tables
        public DbSet<Company> Companies { get; set; }

        public DbSet<Job> Jobs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Job>()
                .Property(j => j.MinimumSalary)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Job>()
                .Property(j => j.MaximumSalary)
                .HasPrecision(18, 2);
        }
    }
}