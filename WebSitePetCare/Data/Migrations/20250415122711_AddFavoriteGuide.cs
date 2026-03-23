using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebSitePetCare.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFavoriteGuide : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FavoriteGuides",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GuideId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FavoriteGuides", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FavoriteGuides_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FavoriteGuides_PetCareGuides_GuideId",
                        column: x => x.GuideId,
                        principalTable: "PetCareGuides",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FavoriteGuides_GuideId",
                table: "FavoriteGuides",
                column: "GuideId");

            migrationBuilder.CreateIndex(
                name: "IX_FavoriteGuides_UserId",
                table: "FavoriteGuides",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FavoriteGuides");
        }
    }
}
