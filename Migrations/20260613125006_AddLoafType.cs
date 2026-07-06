using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace loafline_api.Migrations
{
    /// <inheritdoc />
    public partial class AddLoafType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LoafTypes",
                schema: "app",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Ingredients = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: true),
                    PictureUrl = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                    Created = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    LastModified = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoafTypes", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LoafTypes_Name",
                schema: "app",
                table: "LoafTypes",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LoafTypes",
                schema: "app");
        }
    }
}
