using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgroLinkIA.INF.Migrations
{
    /// <inheritdoc />
    public partial class NormalizarTablasCultivo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EstadosCultivo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descripcion = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.None)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosCultivo", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TiposCultivo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descripcion = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposCultivo", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "TipoCultivoId",
                table: "Cultivos",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "EstadoCultivoId",
                table: "Cultivos",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.DropColumn(
                name: "Estado",
                table: "Cultivos");

            migrationBuilder.CreateIndex(
                name: "IX_EstadosCultivo_Nombre",
                table: "EstadosCultivo",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TiposCultivo_Nombre",
                table: "TiposCultivo",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cultivos_EstadoCultivoId",
                table: "Cultivos",
                column: "EstadoCultivoId");

            migrationBuilder.CreateIndex(
                name: "IX_Cultivos_TipoCultivoId",
                table: "Cultivos",
                column: "TipoCultivoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cultivos_EstadosCultivo_EstadoCultivoId",
                table: "Cultivos",
                column: "EstadoCultivoId",
                principalTable: "EstadosCultivo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Cultivos_TiposCultivo_TipoCultivoId",
                table: "Cultivos",
                column: "TipoCultivoId",
                principalTable: "TiposCultivo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(name: "FK_Cultivos_EstadosCultivo_EstadoCultivoId", table: "Cultivos");
            migrationBuilder.DropForeignKey(name: "FK_Cultivos_TiposCultivo_TipoCultivoId", table: "Cultivos");
            migrationBuilder.DropIndex(name: "IX_Cultivos_EstadoCultivoId", table: "Cultivos");
            migrationBuilder.DropIndex(name: "IX_Cultivos_TipoCultivoId", table: "Cultivos");
            migrationBuilder.DropColumn(name: "EstadoCultivoId", table: "Cultivos");
            migrationBuilder.DropColumn(name: "TipoCultivoId", table: "Cultivos");
            migrationBuilder.DropTable(name: "EstadosCultivo");
            migrationBuilder.DropTable(name: "TiposCultivo");

            migrationBuilder.AddColumn<string>(
                name: "Estado",
                table: "Cultivos",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Activo")
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
