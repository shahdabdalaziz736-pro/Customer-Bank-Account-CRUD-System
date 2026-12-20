using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AssignmentEFCore04.Migrations
{
    /// <inheritdoc />
    public partial class SeedBranchesAndManagers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Managers",
                columns: new[] { "Id", "Email", "FullName", "HireDate", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "hossam.fathy@nationalbank.example", "Hossam Fathy", new DateTime(2018, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "01001234567" },
                    { 2, "salma.mansour@nationalbank.example", "Salma Mansour", new DateTime(2020, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "01007654321" },
                    { 3, "tarek.ezzat@nationalbank.example", "Tarek Ezzat", new DateTime(2021, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "01112223344" }
                });

            migrationBuilder.InsertData(
                table: "Branches",
                columns: new[] { "Code", "Address", "ManagerId", "Name", "PhoneNumber" },
                values: new object[,]
                {
                    { "ALX-01", "45 Corniche Road, Alexandria", 2, "Alexandria Branch", "035551234" },
                    { "CAI-01", "12 Tahrir Square, Cairo", 1, "Cairo Main Branch", "0225551234" },
                    { "GIZ-01", "7 Pyramids Road, Giza", 3, "Giza Branch", "025559876" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "ALX-01");

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "CAI-01");

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "GIZ-01");

            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
