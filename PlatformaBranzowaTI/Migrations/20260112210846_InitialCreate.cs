using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlatformaBranzowaTI.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SensorReports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Timestamp = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Temperature = table.Column<double>(type: "REAL", nullable: false),
                    Humidity = table.Column<double>(type: "REAL", nullable: false),
                    Notes = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SensorReports", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 1, 45.200000000000003, "Normalna praca", 21.5, new DateTime(2026, 1, 12, 17, 18, 46, 428, DateTimeKind.Local).AddTicks(7360) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 2, 44.799999999999997, "Stabilne warunki", 21.699999999999999, new DateTime(2026, 1, 12, 17, 28, 46, 428, DateTimeKind.Local).AddTicks(7380) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 3, 44.100000000000001, null, 22.0, new DateTime(2026, 1, 12, 17, 38, 46, 428, DateTimeKind.Local).AddTicks(7390) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 4, 43.899999999999999, "Lekki wzrost temperatury", 22.300000000000001, new DateTime(2026, 1, 12, 17, 48, 46, 428, DateTimeKind.Local).AddTicks(7390) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 5, 43.5, null, 22.100000000000001, new DateTime(2026, 1, 12, 17, 58, 46, 428, DateTimeKind.Local).AddTicks(7390) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 6, 43.0, null, 21.899999999999999, new DateTime(2026, 1, 12, 18, 8, 46, 428, DateTimeKind.Local).AddTicks(7390) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 7, 42.799999999999997, "Spadek wilgotności", 21.600000000000001, new DateTime(2026, 1, 12, 18, 18, 46, 428, DateTimeKind.Local).AddTicks(7410) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 8, 42.5, null, 21.399999999999999, new DateTime(2026, 1, 12, 18, 28, 46, 428, DateTimeKind.Local).AddTicks(7410) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 9, 42.0, null, 21.199999999999999, new DateTime(2026, 1, 12, 18, 38, 46, 428, DateTimeKind.Local).AddTicks(7410) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 10, 41.799999999999997, "Stabilizacja", 21.0, new DateTime(2026, 1, 12, 18, 48, 46, 428, DateTimeKind.Local).AddTicks(7410) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 11, 41.5, null, 20.899999999999999, new DateTime(2026, 1, 12, 18, 58, 46, 428, DateTimeKind.Local).AddTicks(7420) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 12, 41.200000000000003, null, 20.800000000000001, new DateTime(2026, 1, 12, 19, 8, 46, 428, DateTimeKind.Local).AddTicks(7420) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 13, 41.0, "Warunki optymalne", 20.699999999999999, new DateTime(2026, 1, 12, 19, 18, 46, 428, DateTimeKind.Local).AddTicks(7420) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 14, 40.799999999999997, null, 20.899999999999999, new DateTime(2026, 1, 12, 19, 28, 46, 428, DateTimeKind.Local).AddTicks(7420) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 15, 40.5, null, 21.100000000000001, new DateTime(2026, 1, 12, 19, 38, 46, 428, DateTimeKind.Local).AddTicks(7420) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 16, 40.200000000000003, "Wzrost temperatury", 21.399999999999999, new DateTime(2026, 1, 12, 19, 48, 46, 428, DateTimeKind.Local).AddTicks(7420) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 17, 40.0, null, 21.800000000000001, new DateTime(2026, 1, 12, 19, 58, 46, 428, DateTimeKind.Local).AddTicks(7420) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 18, 39.799999999999997, null, 22.199999999999999, new DateTime(2026, 1, 12, 20, 8, 46, 428, DateTimeKind.Local).AddTicks(7420) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 19, 39.5, "Cieplej niż zwykle", 22.5, new DateTime(2026, 1, 12, 20, 18, 46, 428, DateTimeKind.Local).AddTicks(7430) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 20, 39.200000000000003, null, 22.800000000000001, new DateTime(2026, 1, 12, 20, 28, 46, 428, DateTimeKind.Local).AddTicks(7430) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 21, 39.0, null, 23.0, new DateTime(2026, 1, 12, 20, 38, 46, 428, DateTimeKind.Local).AddTicks(7430) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 22, 38.700000000000003, "Niska wilgotność", 23.199999999999999, new DateTime(2026, 1, 12, 20, 48, 46, 428, DateTimeKind.Local).AddTicks(7430) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 23, 38.5, null, 23.399999999999999, new DateTime(2026, 1, 12, 20, 58, 46, 428, DateTimeKind.Local).AddTicks(7430) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 24, 38.299999999999997, null, 23.600000000000001, new DateTime(2026, 1, 12, 21, 8, 46, 428, DateTimeKind.Local).AddTicks(7430) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 25, 38.0, "Zbliża się próg ostrzegawczy", 23.800000000000001, new DateTime(2026, 1, 12, 21, 18, 46, 428, DateTimeKind.Local).AddTicks(7430) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 26, 37.799999999999997, null, 24.0, new DateTime(2026, 1, 12, 21, 28, 46, 428, DateTimeKind.Local).AddTicks(7430) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 27, 37.5, null, 24.199999999999999, new DateTime(2026, 1, 12, 21, 38, 46, 428, DateTimeKind.Local).AddTicks(7440) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 28, 37.200000000000003, "Wysoka temperatura", 24.399999999999999, new DateTime(2026, 1, 12, 21, 48, 46, 428, DateTimeKind.Local).AddTicks(7440) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 29, 37.0, null, 24.600000000000001, new DateTime(2026, 1, 12, 21, 58, 46, 428, DateTimeKind.Local).AddTicks(7440) });

            migrationBuilder.InsertData(
                table: "SensorReports",
                columns: new[] { "Id", "Humidity", "Notes", "Temperature", "Timestamp" },
                values: new object[] { 30, 36.799999999999997, "Ostatni odczyt", 24.800000000000001, new DateTime(2026, 1, 12, 22, 8, 46, 428, DateTimeKind.Local).AddTicks(7440) });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SensorReports");
        }
    }
}
