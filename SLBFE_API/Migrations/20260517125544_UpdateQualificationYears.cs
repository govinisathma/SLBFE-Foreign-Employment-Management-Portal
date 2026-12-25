using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SLBFE_API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateQualificationYears : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Year",
                table: "Qualifications",
                newName: "StartYear");

            migrationBuilder.AddColumn<int>(
                name: "EndYear",
                table: "Qualifications",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndYear",
                table: "Qualifications");

            migrationBuilder.RenameColumn(
                name: "StartYear",
                table: "Qualifications",
                newName: "Year");
        }
    }
}
