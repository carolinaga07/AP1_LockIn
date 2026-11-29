using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lock_In.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261129165339_CrearTablaPerdidasLlaves : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "PerdidasLlaves",
            columns: table => new
            {
                PerdidaLlaveId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AsignacionId = table.Column<int>(type: "int", nullable: false),
                EstudianteId = table.Column<int>(type: "int", nullable: false),
                LlaveId = table.Column<int>(type: "int", nullable: false),
                OrigenId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                NumeroPerdida = table.Column<int>(type: "int", nullable: false),
                Monto = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                EnviadaRegistro = table.Column<bool>(type: "bit", nullable: false),
                FechaEnvio = table.Column<DateTime>(type: "datetime2", nullable: true),
                PenalizacionRegistroId = table.Column<int>(type: "int", nullable: true),
                IntentosEnvio = table.Column<int>(type: "int", nullable: false),
                ProximoIntento = table.Column<DateTime>(type: "datetime2", nullable: true),
                UltimoError = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PerdidasLlaves", x => x.PerdidaLlaveId);
                table.ForeignKey(
                    name: "FK_PerdidasLlaves_Asignaciones_AsignacionId",
                    column: x => x.AsignacionId,
                    principalTable: "Asignaciones",
                    principalColumn: "AsignacionId");
                table.ForeignKey(
                    name: "FK_PerdidasLlaves_Estudiantes_EstudianteId",
                    column: x => x.EstudianteId,
                    principalTable: "Estudiantes",
                    principalColumn: "EstudianteId");
                table.ForeignKey(
                    name: "FK_PerdidasLlaves_Llaves_LlaveId",
                    column: x => x.LlaveId,
                    principalTable: "Llaves",
                    principalColumn: "LlaveId");
            });

        migrationBuilder.CreateIndex(
            name: "IX_PerdidasLlaves_AsignacionId",
            table: "PerdidasLlaves",
            column: "AsignacionId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PerdidasLlaves_EstudianteId_NumeroPerdida",
            table: "PerdidasLlaves",
            columns: new[] { "EstudianteId", "NumeroPerdida" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PerdidasLlaves_LlaveId",
            table: "PerdidasLlaves",
            column: "LlaveId");

        migrationBuilder.CreateIndex(
            name: "IX_PerdidasLlaves_OrigenId",
            table: "PerdidasLlaves",
            column: "OrigenId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "PerdidasLlaves");
    }
}
