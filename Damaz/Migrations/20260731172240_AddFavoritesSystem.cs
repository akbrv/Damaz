using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Damaz.Migrations
{
    /// <inheritdoc />
    public partial class AddFavoritesSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. YALNIZ ViewCount sütununun əlavə edilməsi qalır
            

            // 2. YALNIZ Favorites cədvəlinin yaradılması qalır
            
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            

            migrationBuilder.RenameTable(
                name: "Favorites",
                newName: "Favorite");

            migrationBuilder.RenameIndex(
                name: "IX_Favorites_ListingId",
                table: "Favorite",
                newName: "IX_Favorite_ListingId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Favorite",
                table: "Favorite",
                columns: new[] { "UserId", "ListingId" });
        }
    }
}
