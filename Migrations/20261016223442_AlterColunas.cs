using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WhatsappDocsAPI.Migrations
{
    /// <inheritdoc />
    public partial class AlterColunas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "medico_uf",
                table: "atestadosmedicos",
                newName: "cons_reg_uf");

            migrationBuilder.RenameColumn(
                name: "medico_nome",
                table: "atestadosmedicos",
                newName: "profissional");

            migrationBuilder.RenameColumn(
                name: "medico_crm",
                table: "atestadosmedicos",
                newName: "num_cons_regional");

            migrationBuilder.RenameColumn(
                name: "hospital",
                table: "atestadosmedicos",
                newName: "local");

            migrationBuilder.CreateIndex(
                name: "ix_atestadosmedicos_celular",
                table: "atestadosmedicos",
                column: "celular");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_atestadosmedicos_celular",
                table: "atestadosmedicos");

            migrationBuilder.RenameColumn(
                name: "profissional",
                table: "atestadosmedicos",
                newName: "medico_nome");

            migrationBuilder.RenameColumn(
                name: "num_cons_regional",
                table: "atestadosmedicos",
                newName: "medico_crm");

            migrationBuilder.RenameColumn(
                name: "local",
                table: "atestadosmedicos",
                newName: "hospital");

            migrationBuilder.RenameColumn(
                name: "cons_reg_uf",
                table: "atestadosmedicos",
                newName: "medico_uf");
        }
    }
}
