using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Registro.API.Migrations;

/// <inheritdoc />
public partial class _20261129151657_InicialRegistro : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Penalizaciones",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                OrigenId = table.Column<Guid>(type: "TEXT", nullable: false),
                Matricula = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                Motivo = table.Column<string>(type: "TEXT", maxLength: 250, nullable: false),
                NumeroPerdida = table.Column<int>(type: "INTEGER", nullable: false),
                Monto = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                Moneda = table.Column<string>(type: "TEXT", maxLength: 3, nullable: false),
                Estado = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                FechaCreacion = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                FechaPago = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                FechaAnulacion = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                MotivoAnulacion = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Penalizaciones", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Penalizaciones_Matricula",
            table: "Penalizaciones",
            column: "Matricula");

        migrationBuilder.CreateIndex(
            name: "IX_Penalizaciones_OrigenId",
            table: "Penalizaciones",
            column: "OrigenId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Penalizaciones");
    }
}
