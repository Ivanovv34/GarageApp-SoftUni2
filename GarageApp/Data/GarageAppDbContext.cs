using GarageApp.Data.Configuration;
using GarageApp.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace GarageApp.Data
{
    public class GarageAppDbContext : DbContext
    {
        public GarageAppDbContext(DbContextOptions<GarageAppDbContext> dbContextOptions)
            : base(dbContextOptions)
        {

        }


        public DbSet<Car> Cars { get; set; } = null;
        public DbSet<Garage> Garages { get; set; } = null;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder
                .ApplyConfigurationsFromAssembly(typeof(GarageAppDbContext).Assembly);

            base.OnModelCreating(modelBuilder);

        }
    }
}

