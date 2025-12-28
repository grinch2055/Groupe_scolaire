using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcoleTawhida.Migrations
{
    /// <inheritdoc />
    public partial class AddEtudiantDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AnneeUniversitaire",
                table: "Etudiants",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Niveau",
                table: "Etudiants",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NumInscription",
                table: "Etudiants",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Statut",
                table: "Etudiants",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Etudiants_NumInscription",
                table: "Etudiants",
                column: "NumInscription",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Etudiants_NumInscription",
                table: "Etudiants");

            migrationBuilder.DropColumn(
                name: "AnneeUniversitaire",
                table: "Etudiants");

            migrationBuilder.DropColumn(
                name: "Niveau",
                table: "Etudiants");

            migrationBuilder.DropColumn(
                name: "NumInscription",
                table: "Etudiants");

            migrationBuilder.DropColumn(
                name: "Statut",
                table: "Etudiants");
        }
    }
}
