using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Tempa.Infrastructure.Persistence
{
    public class FarmDbContext : DbContext
    {
        private readonly IHttpContextAccessor? _httpContextAccesor;
        public FarmDbContext(DbContextOptions<FarmDbContext> options, IHttpContextAccessor? httpContextAccessor) : base(options)
        {
            _httpContextAccesor = httpContextAccessor;
        }

        public DbSet<Farm> Farms { get; set; }
        public DbSet<Animal> Animals { get; set; }
        public DbSet<Feeder> Feeders { get; set; }
        public DbSet<AnimalFeeder> AnimalFeeders { get; set; }


        public override int SaveChanges()
        {
            var currentUser = GetCurrentUserId();
            var entries = ChangeTracker.Entries<BaseEntity>();
            try
            {
                foreach (var entry in entries)
                {
                    switch (entry.State)
                    {
                        case EntityState.Deleted:
                            entry.Entity.DeletedById = currentUser;
                            entry.Entity.DeleteDate = DateTime.UtcNow;
                            break;
                        case EntityState.Modified:
                            entry.Entity.UpdatedById = currentUser;
                            entry.Entity.UpdateDate = DateTime.UtcNow;
                            break;

                        case EntityState.Added:
                            entry.Entity.Id = Guid.NewGuid();
                            entry.Entity.CreateDate = DateTime.UtcNow;
                            entry.Entity.CreatedById = currentUser;
                            entry.Entity.IsDelete = false;
                            break;
                        default:
                            break;
                    }
                }

                return base.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }

        }

        private Guid GetCurrentUserId()
        {
            var userClaim = _httpContextAccesor.HttpContext.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (Guid.TryParse(userClaim, out var useId))
            {
                return useId;
            }
            return Guid.Parse("B299E250-B568-4BB4-AE88-0652CD190DCC");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AnimalFeeder>()
                .HasOne(e => e.Animal)
                .WithMany(a => a.AnimalFeeder)
                .HasForeignKey(e => e.AnimalId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AnimalFeeder>()
                .HasOne(e => e.Feeder)
                .WithMany(af => af.AnimalFeeder)
                .HasForeignKey(e => e.FeederId)
                .OnDelete(DeleteBehavior.Restrict);

        }

    }
}
