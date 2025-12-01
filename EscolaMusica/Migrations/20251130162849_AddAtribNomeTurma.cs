using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EscolaMusica.Migrations
{
    /// <inheritdoc />
    public partial class AddAtribNomeTurma : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Nome",
                table: "Turma",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Nome",
                table: "Turma");
        }
    }
}
