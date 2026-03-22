using Microsoft.EntityFrameworkCore;
using FoodKaliAPI.Models;


namespace FoodKaliAPI.Data
{
    public class FoodKaliDbContext : DbContext
    {
        public FoodKaliDbContext(DbContextOptions<FoodKaliDbContext> options) : base (options)
        {
        }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<FoodDonation> FoodDonations { get; set; }
        public DbSet<PickupRequest> PickupRequests { get; set; }
        public DbSet<DeliveryTracking> DeliveryTracking { get; set; }
    }
}
