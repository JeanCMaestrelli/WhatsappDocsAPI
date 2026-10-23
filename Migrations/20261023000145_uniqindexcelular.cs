using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WhatsappDocsAPI.Migrations
{
    /// <inheritdoc />
    public partial class uniqindexcelular : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_pessoacelulares_celular",
                table: "pessoacelulares");

            migrationBuilder.UpdateData(
                table: "pessoa",
                keyColumn: "id",
                keyValue: 1,
                column: "datacreated",
                value: new DateTime(2026, 10, 22, 21, 1, 45, 22, DateTimeKind.Local).AddTicks(6095));

            migrationBuilder.CreateIndex(
                name: "ix_pessoacelulares_celular",
                table: "pessoacelulares",
                column: "celular",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_pessoacelulares_celular",
                table: "pessoacelulares");

            migrationBuilder.UpdateData(
                table: "pessoa",
                keyColumn: "id",
                keyValue: 1,
                column: "datacreated",
                value: new DateTime(2026, 10, 22, 12, 16, 4, 847, DateTimeKind.Local).AddTicks(2354));

            migrationBuilder.CreateIndex(
                name: "ix_pessoacelulares_celular",
                table: "pessoacelulares",
                column: "celular");
        }
    }
}
