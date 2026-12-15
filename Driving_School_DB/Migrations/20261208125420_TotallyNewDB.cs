using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Driving_School_DB.Migrations
{
    /// <inheritdoc />
    public partial class TotallyNewDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "DrivingInstructors",
                keyColumn: "Id",
                keyValue: 1,
                column: "RegisteredOn",
                value: new DateTime(2026, 12, 8, 14, 54, 19, 996, DateTimeKind.Local).AddTicks(7035));

            migrationBuilder.UpdateData(
                table: "DrivingInstructors",
                keyColumn: "Id",
                keyValue: 2,
                column: "RegisteredOn",
                value: new DateTime(2026, 12, 8, 14, 54, 19, 996, DateTimeKind.Local).AddTicks(7078));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "DrivingInstructors",
                keyColumn: "Id",
                keyValue: 1,
                column: "RegisteredOn",
                value: new DateTime(2026, 12, 1, 8, 20, 50, 593, DateTimeKind.Local).AddTicks(7941));

            migrationBuilder.UpdateData(
                table: "DrivingInstructors",
                keyColumn: "Id",
                keyValue: 2,
                column: "RegisteredOn",
                value: new DateTime(2026, 12, 1, 8, 20, 50, 593, DateTimeKind.Local).AddTicks(8007));
        }
    }
}
