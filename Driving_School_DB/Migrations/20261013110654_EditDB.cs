using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Driving_School_DB.Migrations
{
    /// <inheritdoc />
    public partial class EditDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "DrivingInstructors");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "DrivingInstructors",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
