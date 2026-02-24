using GarageApp.EntityModels;
using GarageApp.EntityModels.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageApp.Data.Configuration
{
    public class CarEntityTypeConfiguration : IEntityTypeConfiguration<Car>
    {
        public void Configure(EntityTypeBuilder<Car> builder)
        {
            builder.HasData(
                new Car
                {
                    Id = 1,
                    Make = "BMW",
                    Model = "M3",
                    Year = 2023,
                    CarChasisType = CarChassisType.Coupe,
                    IsAvailable = true,
                    GarageId = Guid.Parse("f0d2120a-bd24-4ce4-8b98-96815aa2c812")
                },
                new Car
                {
                    Id = 2,
                    Make = "Mercedes-Benz",
                    Model = "SL 500",
                    Year = 2024,
                    CarChasisType = CarChassisType.Cabriolet,
                    IsAvailable = false,
                    GarageId = Guid.Parse("1e7c57b5-ce20-46fd-93d7-98582728e05f")
                },
                new Car
                {
                    Id = 3,
                    Make = "Audi",
                    Model = "Q7",
                    Year = 2023,
                    CarChasisType = CarChassisType.Suv,
                    IsAvailable = true,
                    GarageId = Guid.Parse("8394bdff-0a5d-421c-86f7-91ee460682de")
                }
            );
        }
    }
}
