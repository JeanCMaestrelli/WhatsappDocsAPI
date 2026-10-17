using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace WhatsappDocsAPI.Migrations
{
    /// <inheritdoc />
    public partial class InicialMigInitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "atestadosmedicos",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    paciente = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    medico_nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    medico_crm = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    medico_uf = table.Column<string>(type: "character(2)", fixedLength: true, maxLength: 2, nullable: false),
                    hospital = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    data_emissao = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    cid = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    afastamento_inicio = table.Column<DateOnly>(type: "date", nullable: false),
                    afastamento_duracao_dias = table.Column<int>(type: "integer", nullable: false),
                    criadoem = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    celular = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("atestados_medicos_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "atestadosimagens",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    atestadosmedicosid = table.Column<int>(type: "integer", nullable: false),
                    tipo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dataupload = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    arquivo = table.Column<byte[]>(type: "bytea", nullable: false),
                    mimetype = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_atestadosimagens", x => x.id);
                    table.ForeignKey(
                        name: "FK_atestadosimagens_atestadosmedicos_atestadosmedicosid",
                        column: x => x.atestadosmedicosid,
                        principalTable: "atestadosmedicos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_atestadosimagens_atestadosmedicosid",
                table: "atestadosimagens",
                column: "atestadosmedicosid");

            migrationBuilder.CreateIndex(
                name: "atestados_medicos_paciente_data_emissao_cid_medico_nome_key",
                table: "atestadosmedicos",
                columns: new[] { "paciente", "data_emissao", "cid", "medico_nome" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "atestadosimagens");

            migrationBuilder.DropTable(
                name: "atestadosmedicos");
        }
    }
}
