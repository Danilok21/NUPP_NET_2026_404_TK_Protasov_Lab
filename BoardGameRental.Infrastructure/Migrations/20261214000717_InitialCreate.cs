using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BoardGameRental.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CatalogItems",
                columns: table => new
                {
                    DatabaseId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Title = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    DailyRate = table.Column<decimal>(type: "TEXT", nullable: false),
                    MinimumAge = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatalogItems", x => x.DatabaseId);
                });

            migrationBuilder.CreateTable(
                name: "RentalCustomers",
                columns: table => new
                {
                    DatabaseId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    FullName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 140, nullable: false),
                    MemberNumber = table.Column<string>(type: "TEXT", maxLength: 24, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RentalCustomers", x => x.DatabaseId);
                });

            migrationBuilder.CreateTable(
                name: "BoardGames",
                columns: table => new
                {
                    DatabaseId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MinPlayers = table.Column<int>(type: "INTEGER", nullable: false),
                    MaxPlayers = table.Column<int>(type: "INTEGER", nullable: false),
                    DurationMinutes = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BoardGames", x => x.DatabaseId);
                    table.ForeignKey(
                        name: "FK_BoardGames_CatalogItems_DatabaseId",
                        column: x => x.DatabaseId,
                        principalTable: "CatalogItems",
                        principalColumn: "DatabaseId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RentalCards",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "INTEGER", nullable: false),
                    PickupPoint = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RentalCards", x => x.CustomerId);
                    table.ForeignKey(
                        name: "FK_RentalCards_RentalCustomers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "RentalCustomers",
                        principalColumn: "DatabaseId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GameExpansions",
                columns: table => new
                {
                    DatabaseId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BaseGameId = table.Column<int>(type: "INTEGER", nullable: false),
                    NewScenarios = table.Column<int>(type: "INTEGER", nullable: false),
                    AdditionalPlayerSlots = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameExpansions", x => x.DatabaseId);
                    table.ForeignKey(
                        name: "FK_GameExpansions_BoardGames_BaseGameId",
                        column: x => x.BaseGameId,
                        principalTable: "BoardGames",
                        principalColumn: "DatabaseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GameExpansions_CatalogItems_DatabaseId",
                        column: x => x.DatabaseId,
                        principalTable: "CatalogItems",
                        principalColumn: "DatabaseId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CatalogItems_Id",
                table: "CatalogItems",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GameExpansions_BaseGameId",
                table: "GameExpansions",
                column: "BaseGameId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalCustomers_Id",
                table: "RentalCustomers",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RentalCustomers_MemberNumber",
                table: "RentalCustomers",
                column: "MemberNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GameExpansions");

            migrationBuilder.DropTable(
                name: "RentalCards");

            migrationBuilder.DropTable(
                name: "BoardGames");

            migrationBuilder.DropTable(
                name: "RentalCustomers");

            migrationBuilder.DropTable(
                name: "CatalogItems");
        }
    }
}
