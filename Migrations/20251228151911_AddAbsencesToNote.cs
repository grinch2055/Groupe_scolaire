using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcoleTawhida.Migrations
{
    /// <inheritdoc />
    public partial class AddAbsencesToNote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Absences",
                table: "Notes",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Absences",
                table: "Notes");
        }
    }
}
