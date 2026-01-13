using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlatformaBranzowaTI.Migrations.History
{
    public partial class InitHistory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HistoryDatas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Tags = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistoryDatas", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "HistoryDatas",
                columns: new[] { "Id", "Date", "Description", "ImageUrl", "Tags", "Title" },
                values: new object[] { 1, new DateTime(2025, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stan pola: dojrzewająca kukurydza, częściowo zniszczona roślinność po ostatniej burzy, wymaga podlewania.", "https://cdn.pixabay.com/photo/2015/08/23/14/19/cornfield-902877_960_720.jpg", "#kukurydza #wilgotność #burza", "Pole \"A\" - 01-10-2025" });

            migrationBuilder.InsertData(
                table: "HistoryDatas",
                columns: new[] { "Id", "Date", "Description", "ImageUrl", "Tags", "Title" },
                values: new object[] { 2, new DateTime(2025, 10, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stan pola: dojrzewająca kukurydza, brak nowych uszkodzeń.", "https://cdn.pixabay.com/photo/2015/08/23/14/19/cornfield-902877_960_720.jpg", "#kukurydza #słońce", "Pole \"A\" - 02-10-2025" });

            migrationBuilder.InsertData(
                table: "HistoryDatas",
                columns: new[] { "Id", "Date", "Description", "ImageUrl", "Tags", "Title" },
                values: new object[] { 3, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stan pola: zbiory rozpoczęte.", "https://cdn.pixabay.com/photo/2015/08/23/14/19/cornfield-902877_960_720.jpg", "#kukurydza #zbiory", "Pole \"B\" - 05-10-2025" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HistoryDatas");
        }
    }
}
