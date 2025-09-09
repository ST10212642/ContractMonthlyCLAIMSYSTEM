using Microsoft.EntityFrameworkCore;
using Core.Models;

namespace DataAccess
{
    public class AppDbContext : DbContext
    {
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<Claim> Claims { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<LectureSession> LectureSessions { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Placeholder: No real DB connection for prototype
            // optionsBuilder.UseInMemoryDatabase("ContractClaimDb");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Fluent API for relationships
            modelBuilder.Entity<Claim>()
                .HasOne(c => c.Contract)
                .WithMany(c => c.Claims)
                .HasForeignKey(c => c.ContractId);

            modelBuilder.Entity<LectureSession>()
                .HasOne(ls => ls.Claim)
                .WithMany(c => c.Sessions)
                .HasForeignKey(ls => ls.ClaimId);

            // I need to add more to the data access
        }
    }
}
