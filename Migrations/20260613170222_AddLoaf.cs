using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace loafline_api.Migrations
{
    /// <inheritdoc />
    public partial class AddLoaf : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Loaves",
                schema: "app",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    RecipientId = table.Column<Guid>(type: "uuid", nullable: true),
                    BakedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeliveredOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Created = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    LastModified = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Loaves", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Loaves_LoafTypes_TypeId",
                        column: x => x.TypeId,
                        principalSchema: "app",
                        principalTable: "LoafTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Loaves_Users_RecipientId",
                        column: x => x.RecipientId,
                        principalSchema: "app",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Loaves_RecipientId",
                schema: "app",
                table: "Loaves",
                column: "RecipientId");

            migrationBuilder.CreateIndex(
                name: "IX_Loaves_TypeId",
                schema: "app",
                table: "Loaves",
                column: "TypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Loaves",
                schema: "app");
        }
    }
}
