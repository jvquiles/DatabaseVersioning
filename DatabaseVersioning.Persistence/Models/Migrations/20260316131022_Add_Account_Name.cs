using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DatabaseVersioning.Persistence.Models.Migrations
{
    /// <inheritdoc />
    public partial class Add_Account_Name : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Accounts",
                type: "nchar(10)",
                fixedLength: true,
                maxLength: 10,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                table: "Accounts");
        }
    }
}
