using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EscolaMusica.Migrations
{
    /// <inheritdoc />
    public partial class AddConceitoTurma : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Conceito",
                table: "Matriculas",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Conceito",
                table: "Matriculas");
        }
    }
}
