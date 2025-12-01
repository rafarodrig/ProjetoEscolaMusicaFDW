using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EscolaMusica.Migrations
{
    /// <inheritdoc />
    public partial class RemovAtribAtivaSala : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Ativa",
                table: "Sala");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Ativa",
                table: "Sala",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
