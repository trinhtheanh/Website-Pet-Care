using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebSitePetCare.Data.Migrations
{
    /// <inheritdoc />
    public partial class MakePetCareGuideIdNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_PetCareGuides_PetCareGuideId",
                table: "Comments");

            migrationBuilder.AlterColumn<int>(
                name: "PetCareGuideId",
                table: "Comments",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_PetCareGuides_PetCareGuideId",
                table: "Comments",
                column: "PetCareGuideId",
                principalTable: "PetCareGuides",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_PetCareGuides_PetCareGuideId",
                table: "Comments");

            migrationBuilder.AlterColumn<int>(
                name: "PetCareGuideId",
                table: "Comments",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_PetCareGuides_PetCareGuideId",
                table: "Comments",
                column: "PetCareGuideId",
                principalTable: "PetCareGuides",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
