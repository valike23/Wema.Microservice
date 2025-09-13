using Microsoft.EntityFrameworkCore;
using Wema.Microservice.Domain.Entities;

namespace Wema.Microservice.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<State> States => Set<State>();
        public DbSet<Lga> Lgas => Set<Lga>();
        public DbSet<OtpCode> Otps => Set<OtpCode>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            b.Entity<Customer>(e =>
            {
                e.HasIndex(x => x.PhoneNumber).IsUnique();
                e.HasIndex(x => x.Email).IsUnique();
                e.HasOne(x => x.State).WithMany().HasForeignKey(x => x.StateId);
                e.HasOne(x => x.Lga).WithMany().HasForeignKey(x => x.LgaId);
            });

            b.Entity<Lga>(e =>
            {
                e.HasOne(x => x.State).WithMany(s => s.Lgas).HasForeignKey(x => x.StateId);
                e.HasIndex(x => new { x.StateId, x.Name }).IsUnique(); // enforce LGA belongs to State
            });

            // Minimal seed (add your full NG list later)
            b.Entity<State>().HasData(
                new State { Id = 1, Name = "Lagos" },
                new State { Id = 2, Name = "Ogun" }
            );
            b.Entity<Lga>().HasData(
                new Lga { Id = 1, Name = "Ikeja", StateId = 1 },
                new Lga { Id = 2, Name = "Epe", StateId = 1 },
                new Lga { Id = 3, Name = "Abeokuta North", StateId = 2 }
            );
        }
    }
}
