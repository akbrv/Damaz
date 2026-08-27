using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Damaz.Migrations
{
    /// <inheritdoc />
    public partial class InitialSync : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Bura tamamilə boş qalır.
            // Bu sayədə EF Core köhnə cədvəlləri yenidən yaratmağa çalışmayacaq.
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Bura da tamamilə boş qalır.
        }
    }
}