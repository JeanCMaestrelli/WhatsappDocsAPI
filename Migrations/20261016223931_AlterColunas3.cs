using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WhatsappDocsAPI.Migrations
{
    /// <inheritdoc />
    public partial class AlterColunas3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "criadoem",
                table: "atestadosmedicos",
                newName: "criado_em");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "criado_em",
                table: "atestadosmedicos",
                newName: "criadoem");
        }
    }
}
