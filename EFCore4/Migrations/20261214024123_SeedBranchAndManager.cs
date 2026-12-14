using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EFCore4.Migrations
{
    /// <inheritdoc />
    public partial class SeedBranchAndManager : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerAccounts_Accounts_AccountNumber",
                table: "CustomerAccounts");

            migrationBuilder.InsertData(
                table: "Branches",
                columns: new[] { "Code", "Address", "Name", "PhoneNumber" },
                values: new object[,]
                {
                    { "ALX-01", "Corniche Road, Alexandria", "Alexandria Branch", "035821000" },
                    { "CAI-01", "Tahrir Square, Cairo", "Cairo Main Branch", "0227941000" }
                });

            migrationBuilder.InsertData(
                table: "Managers",
                columns: new[] { "Id", "BranchCode", "Email", "FullName", "HireDate", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "CAI-01", "hany.mahmoud@bank.com", "Hany Mahmoud", new DateTime(2021, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "01012345678" },
                    { 2, "ALX-01", "salma.hassan@bank.com", "Salma Hassan", new DateTime(2022, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "01298765432" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerAccounts_Accounts_AccountNumber",
                table: "CustomerAccounts",
                column: "AccountNumber",
                principalTable: "Accounts",
                principalColumn: "AccountNumber",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerAccounts_Accounts_AccountNumber",
                table: "CustomerAccounts");

            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "ALX-01");

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "CAI-01");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerAccounts_Accounts_AccountNumber",
                table: "CustomerAccounts",
                column: "AccountNumber",
                principalTable: "Accounts",
                principalColumn: "AccountNumber",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
