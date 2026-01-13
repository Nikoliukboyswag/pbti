using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlatformaBranzowaTI.Migrations.History
{
    public partial class AddTestData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "HistoryDatas",
                columns: new[] { "Id", "Date", "Description", "ImageUrl", "Tags", "Title" },
                values: new object[] { 4, new DateTime(2025, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stan pola: zakończenie sezonu.", "https://cdn.pixabay.com/photo/2015/08/23/14/19/cornfield-902877_960_720.jpg", "#kukurydza #jesień", "Pole \"A\" - 12-10-2025" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "HistoryDatas",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
