using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EscolaMusica.Migrations
{
    /// <inheritdoc />
    public partial class AddStatusTurma : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StatusTurma",
                table: "Turma",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StatusTurma",
                table: "Turma");
        }
    }
}
