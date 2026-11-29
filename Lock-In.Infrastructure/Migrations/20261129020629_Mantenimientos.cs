using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lock_In.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261129020629_Mantenimientos : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Mantenimientos",
            columns: table => new
            {
                MantenimientoId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CasilleroId = table.Column<int>(type: "int", nullable: false),
                InspeccionId = table.Column<int>(type: "int", nullable: true),
                UsuarioId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: true),
                FechaFinalizacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                Motivo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                DescripcionTrabajo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                Estado = table.Column<int>(type: "int", nullable: false),
                ReparacionExitosa = table.Column<bool>(type: "bit", nullable: true),
                Observaciones = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Mantenimientos", x => x.MantenimientoId);
                table.ForeignKey(
                    name: "FK_Mantenimientos_AspNetUsers_UsuarioId",
                    column: x => x.UsuarioId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Mantenimientos_Casilleros_CasilleroId",
                    column: x => x.CasilleroId,
                    principalTable: "Casilleros",
                    principalColumn: "CasilleroId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Mantenimientos_Inspecciones_InspeccionId",
                    column: x => x.InspeccionId,
                    principalTable: "Inspecciones",
                    principalColumn: "InspeccionId",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Mantenimientos_CasilleroId",
            table: "Mantenimientos",
            column: "CasilleroId");

        migrationBuilder.CreateIndex(
            name: "IX_Mantenimientos_InspeccionId",
            table: "Mantenimientos",
            column: "InspeccionId");

        migrationBuilder.CreateIndex(
            name: "IX_Mantenimientos_UsuarioId",
            table: "Mantenimientos",
            column: "UsuarioId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Mantenimientos");
    }
}
