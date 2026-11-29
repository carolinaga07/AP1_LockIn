using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lock_In.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261129030222_MantenimientosActualizacion : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Mantenimientos_Casilleros_CasilleroId",
            table: "Mantenimientos");

        migrationBuilder.CreateTable(
            name: "DetalleMantenimientos",
            columns: table => new
            {
                DetalleMantenimientoId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MantenimientoId = table.Column<int>(type: "int", nullable: false),
                CasilleroId = table.Column<int>(type: "int", nullable: false),
                DetalleInspeccionId = table.Column<int>(type: "int", nullable: true),
                TipoMantenimiento = table.Column<int>(type: "int", nullable: false),
                Motivo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                DescripcionTrabajo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                Observaciones = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                ReparacionExitosa = table.Column<bool>(type: "bit", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DetalleMantenimientos", x => x.DetalleMantenimientoId);
                table.ForeignKey(
                    name: "FK_DetalleMantenimientos_Casilleros_CasilleroId",
                    column: x => x.CasilleroId,
                    principalTable: "Casilleros",
                    principalColumn: "CasilleroId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_DetalleMantenimientos_DetalleInspecciones_DetalleInspeccionId",
                    column: x => x.DetalleInspeccionId,
                    principalTable: "DetalleInspecciones",
                    principalColumn: "DetalleId",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_DetalleMantenimientos_Mantenimientos_MantenimientoId",
                    column: x => x.MantenimientoId,
                    principalTable: "Mantenimientos",
                    principalColumn: "MantenimientoId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_DetalleMantenimientos_CasilleroId",
            table: "DetalleMantenimientos",
            column: "CasilleroId");

        migrationBuilder.CreateIndex(
            name: "IX_DetalleMantenimientos_DetalleInspeccionId",
            table: "DetalleMantenimientos",
            column: "DetalleInspeccionId");

        migrationBuilder.CreateIndex(
            name: "IX_DetalleMantenimientos_MantenimientoId",
            table: "DetalleMantenimientos",
            column: "MantenimientoId");

        migrationBuilder.AddForeignKey(
            name: "FK_Mantenimientos_Casilleros_CasilleroId",
            table: "Mantenimientos",
            column: "CasilleroId",
            principalTable: "Casilleros",
            principalColumn: "CasilleroId",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Mantenimientos_Casilleros_CasilleroId",
            table: "Mantenimientos");

        migrationBuilder.DropTable(
            name: "DetalleMantenimientos");

        migrationBuilder.AddForeignKey(
            name: "FK_Mantenimientos_Casilleros_CasilleroId",
            table: "Mantenimientos",
            column: "CasilleroId",
            principalTable: "Casilleros",
            principalColumn: "CasilleroId",
            onDelete: ReferentialAction.Restrict);
    }
}
