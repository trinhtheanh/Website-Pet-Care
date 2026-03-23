using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebSitePetCare.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCreatedDateAndViewCountToPetCareGuide : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "PetCareGuides",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ViewCount",
                table: "PetCareGuides",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "PetCareGuides");

            migrationBuilder.DropColumn(
                name: "ViewCount",
                table: "PetCareGuides");
        }
    }
}
