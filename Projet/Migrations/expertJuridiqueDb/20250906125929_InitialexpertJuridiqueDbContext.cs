using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Projet.Migrations.expertJuridiqueDb
{
    /// <inheritdoc />
    public partial class InitialexpertJuridiqueDbContext : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "expertJuridiques",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    specialite = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nombre_experience = table.Column<int>(type: "int", nullable: false),
                    telephone = table.Column<int>(type: "int", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    desciption = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_expertJuridiques", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "expertJuridiques");
        }
    }
}
