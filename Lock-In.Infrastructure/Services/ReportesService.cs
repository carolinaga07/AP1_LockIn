using Aplicada1.Core;
using Lock_In.Core.DTO;
using Lock_In.Core.Enums;
using Lock_In.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Lock_In.Infrastructure.Services;

public class ReportesService(IDbContextFactory<Contexto> contextFactory) : IServiceResult<ReporteGeneralDto, int>
{
    private static readonly string[] NombresMeses =
    [
        "Ene", "Feb", "Mar", "Abr", "May", "Jun",
        "Jul", "Ago", "Sep", "Oct", "Nov", "Dic"
    ];

    public async Task<Result> Guardar(ReporteGeneralDto entidad)
    {
        return Result.Failure(new Error(
            "Operación no soportada",
            "Los reportes generales se calculan dinámicamente y no se guardan directamente."));
    }

    public async Task<Result<ReporteGeneralDto?>> Buscar(int id)
    {
        var reporte = await ObtenerReporteGeneralAsync(id);
        return reporte.IsSuccess
            ? Result.Success<ReporteGeneralDto?>(reporte.Value)
            : Result.Failure<ReporteGeneralDto?>(reporte.Error!);
    }

    public async Task<Result<List<ReporteGeneralDto>>> GetList(Expression<Func<ReporteGeneralDto, bool>> criterio)
    {
        var anioActual = DateTime.UtcNow.Year;
        var reporte = await ObtenerReporteGeneralAsync(anioActual);

        if (!reporte.IsSuccess || reporte.Value is null)
        {
            return Result.Failure<List<ReporteGeneralDto>>(reporte.Error!);
        }

        var lista = new List<ReporteGeneralDto> { reporte.Value }
            .AsQueryable()
            .Where(criterio)
            .ToList();

        return Result.Success(lista);
    }

    public async Task<Result> Eliminar(int id)
    {
        return Result.Failure(new Error(
            "Operación no soportada",
            "Los reportes generales no se eliminan."));
    }

    public async Task<Result<ReporteGeneralDto>> ObtenerReporteGeneralAsync(int anio)
    {
        try
        {
            await using var contexto = await contextFactory.CreateDbContextAsync();

            var solicitudesAnio = await contexto.Solicitudes
                .AsNoTracking()
                .Where(s => s.FechaSolicitud.Year == anio)
                .ToListAsync();

            var inspeccionesAnio = await contexto.Inspecciones
                .AsNoTracking()
                .Where(i => i.Fecha.Year == anio)
                .ToListAsync();

            var mantenimientosAnio = await contexto.Mantenimientos
                .AsNoTracking()
                .Where(m => m.FechaRegistro.Year == anio)
                .ToListAsync();

            var casilleros = await contexto.Casilleros
                .AsNoTracking()
                .ToListAsync();

            var llaves = await contexto.Llaves
                .AsNoTracking()
                .ToListAsync();

            var perdidasAnio = await contexto.PerdidasLlaves
                .AsNoTracking()
                .CountAsync(p => p.FechaRegistro.Year == anio);

            var aprobadas = solicitudesAnio.Count(s => s.Estado == EstadoSolicitud.Aprobada);
            var rechazadas = solicitudesAnio.Count(s => s.Estado == EstadoSolicitud.Rechazada);
            var canceladas = solicitudesAnio.Count(s => s.Estado == EstadoSolicitud.Cancelada);

            var totalInspecciones = inspeccionesAnio.Count;
            var totalMantenimientos = mantenimientosAnio.Count;

            var disponibles = casilleros.Count(c => c.Estado == EstadoCasillero.Disponible);
            var ocupados = casilleros.Count(c => c.Estado == EstadoCasillero.Ocupado);
            var inaccesibles = casilleros.Count(c => c.Estado == EstadoCasillero.Inaccesible);

            var llavesDisponibles = llaves.Count(l => l.Activa && l.Estado == EstadoLlave.Disponible);
            var llavesEntregadas = llaves.Count(l => l.Estado == EstadoLlave.Entregada);
            var llavesDeterioradas = llaves.Count(l => l.Estado == EstadoLlave.Deteriorada);
            var llavesPerdidas = perdidasAnio > 0
                ? perdidasAnio
                : llaves.Count(l => l.Estado == EstadoLlave.Perdida);

            var movimientosPorMes = Enumerable.Range(1, 12)
                .Select(mes =>
                {
                    var solicitudesMes = solicitudesAnio.Where(s => s.FechaSolicitud.Month == mes);
                    return new MovimientoMensualDto
                    {
                        Mes = mes,
                        NombreMes = NombresMeses[mes - 1],
                        SolicitudesAprobadas = solicitudesMes.Count(s => s.Estado == EstadoSolicitud.Aprobada),
                        SolicitudesRechazadas = solicitudesMes.Count(s => s.Estado == EstadoSolicitud.Rechazada),
                        SolicitudesCanceladas = solicitudesMes.Count(s => s.Estado == EstadoSolicitud.Cancelada),
                        Inspecciones = inspeccionesAnio.Count(i => i.Fecha.Month == mes),
                        Mantenimientos = mantenimientosAnio.Count(m => m.FechaRegistro.Month == mes)
                    };
                })
                .ToList();

            var estadoCasilleros = new List<DistribucionEstadoDto>
            {
                new() { Etiqueta = "Disponibles", Cantidad = disponibles },
                new() { Etiqueta = "Ocupados", Cantidad = ocupados },
                new() { Etiqueta = "Inaccesibles", Cantidad = inaccesibles }
            };

            var estadoLlaves = new List<DistribucionEstadoDto>
            {
                new() { Etiqueta = "Disponibles", Cantidad = llavesDisponibles },
                new() { Etiqueta = "Entregadas", Cantidad = llavesEntregadas },
                new() { Etiqueta = "Pérdidas", Cantidad = llavesPerdidas },
                new() { Etiqueta = "Deterioradas", Cantidad = llavesDeterioradas }
            };

            var casillerosDestacados = casilleros
                .Select(c => new
                {
                    Casillero = c,
                    TotalSolicitudes = solicitudesAnio.Count(s => s.CasilleroId == c.CasilleroId)
                })
                .OrderByDescending(x => x.TotalSolicitudes)
                .ThenBy(x => x.Casillero.Numero)
                .Take(5)
                .Select((x, index) => new CasilleroDestacadoDto
                {
                    Posicion = index + 1,
                    CasilleroId = x.Casillero.CasilleroId,
                    NumeroCasillero = x.Casillero.Numero,
                    Fila = x.Casillero.Fila,
                    EstadoActual = x.Casillero.Estado.ToString(),
                    TotalSolicitudes = x.TotalSolicitudes
                })
                .ToList();

            var dto = new ReporteGeneralDto
            {
                Anio = anio,
                Kpis = new ResumenKpiLockInDto
                {
                    SolicitudesAprobadas = aprobadas,
                    SolicitudesRechazadas = rechazadas,
                    SolicitudesCanceladas = canceladas,
                    TotalInspecciones = totalInspecciones,
                    TotalMantenimientos = totalMantenimientos,
                    CasillerosDisponibles = disponibles,
                    CasillerosOcupados = ocupados,
                    CasillerosInaccesibles = inaccesibles,
                    LlavesDisponibles = llavesDisponibles,
                    LlavesPerdidas = llavesPerdidas
                },
                MovimientosPorMes = movimientosPorMes,
                EstadoCasilleros = estadoCasilleros,
                EstadoLlaves = estadoLlaves,
                CasillerosDestacados = casillerosDestacados
            };

            return Result.Success(dto);
        }
        catch (Exception)
        {
            return Result.Failure<ReporteGeneralDto>(new Error(
                "Error al generar reporte",
                "No se pudieron cargar las métricas del reporte general."));
        }
    }
}
