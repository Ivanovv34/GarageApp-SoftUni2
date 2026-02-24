using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GarageApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialCarsAndGarages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Garages",
                columns: new[] { "Id", "Location", "Name" },
                values: new object[,]
                {
                    { new Guid("1e7c57b5-ce20-46fd-93d7-98582728e05f"), "456 Oak Avenue, Los Angeles, CA", "Quick Fix Garage" },
                    { new Guid("8394bdff-0a5d-421c-86f7-91ee460682de"), "789 Pine Road, Chicago, IL", "Elite Motors Workshop" },
                    { new Guid("f0d2120a-bd24-4ce4-8b98-96815aa2c812"), "123 Main Street, New York, NY", "Premium Auto Service" }
                });

            migrationBuilder.InsertData(
                table: "Cars",
                columns: new[] { "Id", "CarChasisType", "GarageId", "IsAvailable", "Make", "Model", "Year" },
                values: new object[,]
                {
                    { 1, 1, new Guid("f0d2120a-bd24-4ce4-8b98-96815aa2c812"), true, "BMW", "M3", 2023 },
                    { 2, 2, new Guid("1e7c57b5-ce20-46fd-93d7-98582728e05f"), false, "Mercedes-Benz", "SL 500", 2024 },
                    { 3, 3, new Guid("8394bdff-0a5d-421c-86f7-91ee460682de"), true, "Audi", "Q7", 2023 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Garages",
                keyColumn: "Id",
                keyValue: new Guid("1e7c57b5-ce20-46fd-93d7-98582728e05f"));

            migrationBuilder.DeleteData(
                table: "Garages",
                keyColumn: "Id",
                keyValue: new Guid("8394bdff-0a5d-421c-86f7-91ee460682de"));

            migrationBuilder.DeleteData(
                table: "Garages",
                keyColumn: "Id",
                keyValue: new Guid("f0d2120a-bd24-4ce4-8b98-96815aa2c812"));
        }
    }
}
