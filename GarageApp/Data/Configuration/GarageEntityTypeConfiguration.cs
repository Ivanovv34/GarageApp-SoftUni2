using GarageApp.EntityModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GarageApp.Data.Configuration
{
    public class GarageEntityTypeConfiguration : IEntityTypeConfiguration<Garage>
    {
        public void Configure(EntityTypeBuilder<Garage> builder)
        {
            builder.HasData(
                new Garage
                {
                    Id = Guid.Parse("f0d2120a-bd24-4ce4-8b98-96815aa2c812"),
                    Name = "Premium Auto Service",
                    Location = "123 Main Street, New York, NY"
                },
                new Garage
                {
                    Id = Guid.Parse("1e7c57b5-ce20-46fd-93d7-98582728e05f"),
                    Name = "Quick Fix Garage",
                    Location = "456 Oak Avenue, Los Angeles, CA"
                },
                new Garage
                {
                    Id = Guid.Parse("8394bdff-0a5d-421c-86f7-91ee460682de"),
                    Name = "Elite Motors Workshop",
                    Location = "789 Pine Road, Chicago, IL"
                }
            );
        }
    }
}
