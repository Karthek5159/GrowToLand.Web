using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GrowToLand.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddSalaryTypeToJob : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SalaryType",
                table: "Jobs",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SalaryType",
                table: "Jobs");
        }
    }
}
