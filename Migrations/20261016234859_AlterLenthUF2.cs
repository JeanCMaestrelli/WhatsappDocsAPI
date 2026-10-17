using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WhatsappDocsAPI.Migrations
{
    /// <inheritdoc />
    public partial class AlterLenthUF2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "cons_reg_uf",
                table: "atestadosmedicos",
                type: "character(15)",
                fixedLength: true,
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character(2)",
                oldFixedLength: true,
                oldMaxLength: 2);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "cons_reg_uf",
                table: "atestadosmedicos",
                type: "character(2)",
                fixedLength: true,
                maxLength: 2,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character(15)",
                oldFixedLength: true,
                oldMaxLength: 15);
        }
    }
}
