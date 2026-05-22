using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DailyCup.Migrations
{
    /// <inheritdoc />
    public partial class SeedMoreProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Category", "Description", "ImageUrl" },
                values: new object[] { "Coffee", "Strong and bold classic espresso shot, the heart of every great coffee drink.", "/assets/hero-cafe-DmR8MqQT.jpg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Category", "Description", "ImageUrl" },
                values: new object[] { "Coffee", "Smooth espresso with steamed milk and velvety microfoam on top.", "/assets/hero-cafe-DmR8MqQT.jpg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Category", "Description", "ImageUrl" },
                values: new object[] { "Pastries", "Buttery, flaky pastry baked fresh every morning.", "/assets/hero-cafe-DmR8MqQT.jpg" });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "Description", "ImageUrl", "IsAvailable", "Name", "Price" },
                values: new object[,]
                {
                    { 4, "Coffee", "Espresso with equal parts steamed milk and milk foam.", "/assets/hero-cafe-DmR8MqQT.jpg", true, "Cappuccino", 4.00m },
                    { 5, "Cold Drinks", "Premium Japanese matcha with cold oat milk.", "/assets/hero-cafe-DmR8MqQT.jpg", true, "Iced Matcha", 5.50m },
                    { 6, "Pastries", "Moist muffin loaded with juicy blueberries.", "/assets/hero-cafe-DmR8MqQT.jpg", true, "Blueberry Muffin", 3.25m },
                    { 7, "Cold Drinks", "Espresso shots over ice with cold water — smooth and refreshing.", "/assets/hero-cafe-DmR8MqQT.jpg", true, "Iced Americano", 4.00m },
                    { 8, "Tea", "Spiced black tea with steamed milk and honey.", "/assets/hero-cafe-DmR8MqQT.jpg", true, "Chai Latte", 4.75m }
                });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 25, 13, 16, 13, 639, DateTimeKind.Utc).AddTicks(291));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Category", "Description", "ImageUrl" },
                values: new object[] { "Drinks", "Strong and bold classic espresso.", "/assets/placeholder-cat.jpg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Category", "Description", "ImageUrl" },
                values: new object[] { "Drinks", "Smooth espresso with steamed milk.", "/assets/placeholder-cat.jpg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Category", "Description", "ImageUrl" },
                values: new object[] { "Drinks", "Buttery, flaky pastry.", "/assets/placeholder-cat.jpg" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 25, 13, 11, 34, 493, DateTimeKind.Utc).AddTicks(5474));
        }
    }
}
