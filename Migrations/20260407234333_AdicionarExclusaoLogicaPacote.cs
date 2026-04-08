using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GerenciamentoAgenciaTurismo.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarExclusaoLogicaPacote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CidadesDestino_PacotesTuristicos_PacoteTuristicoId",
                table: "CidadesDestino");

            migrationBuilder.DropIndex(
                name: "IX_CidadesDestino_PacoteTuristicoId",
                table: "CidadesDestino");

            migrationBuilder.DropColumn(
                name: "PacoteTuristicoId",
                table: "CidadesDestino");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "PacotesTuristicos",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "CidadeDestinoPacoteTuristico",
                columns: table => new
                {
                    CidadesDestinoId = table.Column<int>(type: "INTEGER", nullable: false),
                    PacoteTuristicoId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CidadeDestinoPacoteTuristico", x => new { x.CidadesDestinoId, x.PacoteTuristicoId });
                    table.ForeignKey(
                        name: "FK_CidadeDestinoPacoteTuristico_CidadesDestino_CidadesDestinoId",
                        column: x => x.CidadesDestinoId,
                        principalTable: "CidadesDestino",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CidadeDestinoPacoteTuristico_PacotesTuristicos_PacoteTuristicoId",
                        column: x => x.PacoteTuristicoId,
                        principalTable: "PacotesTuristicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CidadeDestinoPacoteTuristico_PacoteTuristicoId",
                table: "CidadeDestinoPacoteTuristico",
                column: "PacoteTuristicoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CidadeDestinoPacoteTuristico");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "PacotesTuristicos");

            migrationBuilder.AddColumn<int>(
                name: "PacoteTuristicoId",
                table: "CidadesDestino",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CidadesDestino_PacoteTuristicoId",
                table: "CidadesDestino",
                column: "PacoteTuristicoId");

            migrationBuilder.AddForeignKey(
                name: "FK_CidadesDestino_PacotesTuristicos_PacoteTuristicoId",
                table: "CidadesDestino",
                column: "PacoteTuristicoId",
                principalTable: "PacotesTuristicos",
                principalColumn: "Id");
        }
    }
}
