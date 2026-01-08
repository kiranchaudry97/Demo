using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Demo.Web.Data;

#nullable disable

namespace Demo.Web.Data.Migrations
{
    // Migratie: AanmaakInitialeDatabase
    // Korte uitleg (NL):
    // - Maakt tabellen Boeken, Klanten en Orders aan
    // - Seed data voor demo boeken en een demo klant
    [DbContext(typeof(AppDbContext))]
    [Migration("20260108000000_AanmaakInitialeDatabase")]
    public partial class AanmaakInitialeDatabase : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Boeken",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Titel = table.Column<string>(type: "TEXT", nullable: false),
                    Prijs = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Boeken", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Klanten",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Naam = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    Adres = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Klanten", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    KlantId = table.Column<Guid>(type: "TEXT", nullable: false),
                    BoekId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Aantal = table.Column<int>(type: "INTEGER", nullable: false),
                    TotaalPrijs = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AangemaaktOp = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Boeken_BoekId",
                        column: x => x.BoekId,
                        principalTable: "Boeken",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Orders_Klanten_KlantId",
                        column: x => x.KlantId,
                        principalTable: "Klanten",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // Seed boeken
            migrationBuilder.InsertData(
                table: "Boeken",
                columns: new[] { "Id", "Titel", "Prijs" },
                values: new object[] { Guid.Parse("11111111-1111-1111-1111-111111111111"), "C# in Depth", 49.99m });

            migrationBuilder.InsertData(
                table: "Boeken",
                columns: new[] { "Id", "Titel", "Prijs" },
                values: new object[] { Guid.Parse("22222222-2222-2222-2222-222222222222"), "ASP.NET Core Unleashed", 59.50m });

            migrationBuilder.InsertData(
                table: "Boeken",
                columns: new[] { "Id", "Titel", "Prijs" },
                values: new object[] { Guid.Parse("33333333-3333-3333-3333-333333333333"), "Entity Framework Core Cookbook", 39.00m });

            migrationBuilder.InsertData(
                table: "Boeken",
                columns: new[] { "Id", "Titel", "Prijs" },
                values: new object[] { Guid.Parse("44444444-4444-4444-4444-444444444444"), "Pro LINQ", 34.95m });

            migrationBuilder.InsertData(
                table: "Boeken",
                columns: new[] { "Id", "Titel", "Prijs" },
                values: new object[] { Guid.Parse("55555555-5555-5555-5555-555555555555"), "Design Patterns in C#", 45.00m });

            migrationBuilder.InsertData(
                table: "Boeken",
                columns: new[] { "Id", "Titel", "Prijs" },
                values: new object[] { Guid.Parse("66666666-6666-6666-6666-666666666666"), "Clean Code C# Edition", 42.50m });

            migrationBuilder.InsertData(
                table: "Boeken",
                columns: new[] { "Id", "Titel", "Prijs" },
                values: new object[] { Guid.Parse("77777777-7777-7777-7777-777777777777"), "Concurrency in .NET", 54.00m });

            migrationBuilder.InsertData(
                table: "Boeken",
                columns: new[] { "Id", "Titel", "Prijs" },
                values: new object[] { Guid.Parse("88888888-8888-8888-8888-888888888888"), "Microservices with .NET", 61.25m });

            migrationBuilder.InsertData(
                table: "Boeken",
                columns: new[] { "Id", "Titel", "Prijs" },
                values: new object[] { Guid.Parse("99999999-9999-9999-9999-999999999999"), "Practical Azure", 57.75m });

            migrationBuilder.InsertData(
                table: "Boeken",
                columns: new[] { "Id", "Titel", "Prijs" },
                values: new object[] { Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee"), "Refactoring .NET", 48.00m });

            migrationBuilder.InsertData(
                table: "Boeken",
                columns: new[] { "Id", "Titel", "Prijs" },
                values: new object[] { Guid.Parse("bbbbbbbb-cccc-dddd-eeee-ffffffffffff"), "Docker for .NET Developers", 36.50m });

            migrationBuilder.InsertData(
                table: "Boeken",
                columns: new[] { "Id", "Titel", "Prijs" },
                values: new object[] { Guid.Parse("cccccccc-dddd-eeee-ffff-000000000000"), "Advanced ASP.NET Core", 64.00m });

            // seed klant
            migrationBuilder.InsertData(
                table: "Klanten",
                columns: new[] { "Id", "Naam", "Email", "Adres" },
                values: new object[] { Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Demo Klant", "demo@example.com", "Demo Straat 1" });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_BoekId",
                table: "Orders",
                column: "BoekId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_KlantId",
                table: "Orders",
                column: "KlantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Orders");
            migrationBuilder.DropTable(name: "Boeken");
            migrationBuilder.DropTable(name: "Klanten");
        }
    }
}
