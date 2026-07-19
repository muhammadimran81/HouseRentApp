using HouseRentApp.Models;
using Microsoft.EntityFrameworkCore;

namespace HouseRentApp.Data
{
    public class HouseDBContext:DbContext
    {
        
        public HouseDBContext(DbContextOptions<HouseDBContext> options) 
            : base(options) 
        {

        }
        public DbSet<HouseEntity>Houses { get; set; }

        public DbSet<BidEntity> Bids { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            SeedData.Seed(modelBuilder);
        }

    }
}
