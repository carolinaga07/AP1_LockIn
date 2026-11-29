using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lock_In.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261129195722_AgregarEstadoPenalizacionesRegistro : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "EstadoRegistro",
            table: "PerdidasLlaves",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "FechaAnulacionRegistro",
            table: "PerdidasLlaves",
            type: "datetime2",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "FechaPagoRegistro",
            table: "PerdidasLlaves",
            type: "datetime2",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "UltimaConsultaRegistro",
            table: "PerdidasLlaves",
            type: "datetime2",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "EstadoRegistro",
            table: "PerdidasLlaves");

        migrationBuilder.DropColumn(
            name: "FechaAnulacionRegistro",
            table: "PerdidasLlaves");

        migrationBuilder.DropColumn(
            name: "FechaPagoRegistro",
            table: "PerdidasLlaves");

        migrationBuilder.DropColumn(
            name: "UltimaConsultaRegistro",
            table: "PerdidasLlaves");
    }
}
