using Aplicada1.Core;
using Lock_In.Core.Entities;
using Lock_In.Core.Enums;
using Lock_In.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Lock_In.Infrastructure.Services
{
    public class MantenimientosService(
    IDbContextFactory<Contexto> contextFactory
) : IServiceResult<Mantenimientos, int>
    {
        public async Task<Result> Guardar(Mantenimientos mantenimiento)
        {
            if (mantenimiento.Detalles == null || !mantenimiento.Detalles.Any())
            {
                return Result.Failure(new Error(
                    "Sin detalles",
                    "Debe agregar al menos un casillero al mantenimiento."));
            }

            if (string.IsNullOrWhiteSpace(mantenimiento.UsuarioId))
            {
                return Result.Failure(new Error(
                    "Usuario requerido",
                    "Debe indicar el usuario responsable del mantenimiento."));
            }

            if (mantenimiento.Detalles.GroupBy(d => d.CasilleroId).Any(g => g.Count() > 1))
            {
                return Result.Failure(new Error(
                    "Casilleros duplicados",
                    "No puede agregar el mismo casillero dos veces en el mismo mantenimiento."));
            }

            var idsCasilleros = mantenimiento.Detalles.Select(d => d.CasilleroId).ToList();
            if (idsCasilleros.Any(id => id <= 0))
            {
                return Result.Failure(new Error(
                    "Casillero inválido",
                    "Seleccione casilleros válidos."));
            }

            await using var contexto = await contextFactory.CreateDbContextAsync();

            var cantidadCasilleros = await contexto.Casilleros
                .CountAsync(c => idsCasilleros.Contains(c.CasilleroId));

            if (cantidadCasilleros != idsCasilleros.Count)
            {
                return Result.Failure(new Error(
                    "Casilleros no encontrados",
                    "Uno o más casilleros indicados no existen."));
            }

            var usuarioExiste = await contexto.Users
                .AnyAsync(u => u.Id == mantenimiento.UsuarioId);

            if (!usuarioExiste)
            {
                return Result.Failure(new Error(
                    "Usuario no encontrado",
                    "El usuario responsable no existe."));
            }

            if (mantenimiento.InspeccionId.HasValue)
            {
                var inspeccionExiste = await contexto.Inspecciones
                    .AnyAsync(i => i.InspeccionId == mantenimiento.InspeccionId.Value);

                if (!inspeccionExiste)
                {
                    return Result.Failure(new Error(
                        "Inspección no encontrada",
                        "La inspección vinculada no existe."));
                }
            }

            if (mantenimiento.Estado == EstadoMantenimiento.Finalizado &&
                mantenimiento.Detalles.Any(d => !d.ReparacionExitosa.HasValue))
            {
                return Result.Failure(new Error(
                    "Resultado incompleto",
                    "Debe indicar si la reparación fue exitosa en cada casillero antes de finalizar el mantenimiento."));
            }

            await using var transaccion = await contexto.Database.BeginTransactionAsync();

            if (mantenimiento.MantenimientoId == 0)
            {
                mantenimiento.FechaRegistro = mantenimiento.FechaRegistro == default
                    ? DateTime.UtcNow
                    : mantenimiento.FechaRegistro;

                if (mantenimiento.Estado == EstadoMantenimiento.EnProceso && !mantenimiento.FechaInicio.HasValue)
                {
                    mantenimiento.FechaInicio = DateTime.UtcNow;
                }

                if (mantenimiento.Estado == EstadoMantenimiento.Finalizado)
                {
                    mantenimiento.FechaFinalizacion ??= DateTime.UtcNow;
                }

                foreach (var detalle in mantenimiento.Detalles)
                {
                    detalle.Motivo = detalle.Motivo?.Trim();
                    detalle.DescripcionTrabajo = detalle.DescripcionTrabajo?.Trim();
                    detalle.Observaciones = detalle.Observaciones?.Trim();
                }

                contexto.Mantenimientos.Add(mantenimiento);
                var guardado = await contexto.SaveChangesAsync();

                if (guardado <= 0)
                {
                    return Result.Failure(new Error(
                        "Error al guardar",
                        "No se pudo registrar el mantenimiento."));
                }

                if (mantenimiento.Estado == EstadoMantenimiento.Finalizado)
                {
                    var resultadoRehab = await RehabilitarCasillerosExitosos(contexto, mantenimiento.Detalles);
                    if (!resultadoRehab.IsSuccess)
                    {
                        return resultadoRehab;
                    }
                }

                await transaccion.CommitAsync();
                return Result.Success();
            }

            var existente = await contexto.Mantenimientos
                .Include(m => m.Detalles)
                .FirstOrDefaultAsync(m => m.MantenimientoId == mantenimiento.MantenimientoId);

            if (existente == null)
            {
                return Result.Failure(new Error(
                    "Mantenimiento no encontrado",
                    "El mantenimiento indicado no existe."));
            }

            if (existente.Estado == EstadoMantenimiento.Finalizado)
            {
                return Result.Failure(new Error(
                    "Mantenimiento finalizado",
                    "No se puede modificar un mantenimiento ya finalizado."));
            }

            existente.InspeccionId = mantenimiento.InspeccionId;
            existente.UsuarioId = mantenimiento.UsuarioId;
            existente.Observaciones = mantenimiento.Observaciones?.Trim();

            if (existente.Estado == EstadoMantenimiento.Pendiente &&
                mantenimiento.Estado == EstadoMantenimiento.EnProceso &&
                !existente.FechaInicio.HasValue)
            {
                existente.FechaInicio = mantenimiento.FechaInicio ?? DateTime.UtcNow;
            }

            existente.Estado = mantenimiento.Estado;

            if (existente.Estado == EstadoMantenimiento.Finalizado)
            {
                existente.FechaFinalizacion = mantenimiento.FechaFinalizacion ?? DateTime.UtcNow;
            }

            contexto.DetalleMantenimientos.RemoveRange(existente.Detalles);

            existente.Detalles = mantenimiento.Detalles
                .Select(d => new DetalleMantenimientos
                {
                    CasilleroId = d.CasilleroId,
                    DetalleInspeccionId = d.DetalleInspeccionId,
                    TipoMantenimiento = d.TipoMantenimiento,
                    Motivo = d.Motivo?.Trim(),
                    DescripcionTrabajo = d.DescripcionTrabajo?.Trim(),
                    Observaciones = d.Observaciones?.Trim(),
                    ReparacionExitosa = d.ReparacionExitosa
                })
                .ToList();

            await contexto.SaveChangesAsync();

            if (existente.Estado == EstadoMantenimiento.Finalizado)
            {
                var resultadoRehab = await RehabilitarCasillerosExitosos(contexto, existente.Detalles);
                if (!resultadoRehab.IsSuccess)
                {
                    return resultadoRehab;
                }
            }

            await transaccion.CommitAsync();
            return Result.Success();
        }

        private static async Task<Result> RehabilitarCasillerosExitosos(
            Contexto contexto,
            IEnumerable<DetalleMantenimientos> detalles)
        {
            var exitosos = detalles.Where(d => d.ReparacionExitosa == true).ToList();

            foreach (var detalle in exitosos)
            {
                var casillero = await contexto.Casilleros
                    .Include(c => c.Llave)
                    .Include(c => c.Asignaciones)
                    .FirstOrDefaultAsync(c => c.CasilleroId == detalle.CasilleroId);

                if (casillero == null)
                {
                    return Result.Failure(new Error(
                        "Casillero no encontrado",
                        $"El casillero con ID {detalle.CasilleroId} no existe."));
                }

                if (casillero.Estado != EstadoCasillero.Inaccesible)
                {
                    continue;
                }

                bool tieneAsignacionActiva = casillero.Asignaciones
                    .Any(a => a.Estado == EstadoAsignacion.Activa);

                if (!tieneAsignacionActiva)
                {
                    bool llaveNoOperativa = casillero.Llave != null &&
                        (!casillero.Llave.Activa ||
                         casillero.Llave.Estado == EstadoLlave.Perdida ||
                         casillero.Llave.Estado == EstadoLlave.Deteriorada);

                    if (llaveNoOperativa)
                    {
                        return Result.Failure(new Error(
                            "Llave no operativa",
                            $"El casillero #{casillero.Numero} no puede rehabilitarse mientras su llave esté perdida, deteriorada o inactiva."));
                    }

                    casillero.Estado = EstadoCasillero.Disponible;
                    casillero.LlaveDisponible = true;
                    if (casillero.Llave != null)
                    {
                        casillero.Llave.Estado = EstadoLlave.Disponible;
                        casillero.Llave.Activa = true;
                    }
                }
                else
                {
                    casillero.Estado = EstadoCasillero.Ocupado;
                }

                casillero.MotivoInaccesibilidad = null;
            }

            await contexto.SaveChangesAsync();
            return Result.Success();
        }

        public async Task<Result<Mantenimientos?>> Buscar(int mantenimientoId)
        {
            await using var contexto = await contextFactory.CreateDbContextAsync();

            var mantenimiento = await contexto.Mantenimientos
                .AsNoTracking()
                .Include(m => m.Inspeccion)
                .Include(m => m.UsuarioResponsable)
                .Include(m => m.Detalles)
                    .ThenInclude(d => d.Casillero)
                .Include(m => m.Detalles)
                    .ThenInclude(d => d.DetalleInspeccion)
                .FirstOrDefaultAsync(m => m.MantenimientoId == mantenimientoId);

            return Result.Success(mantenimiento);
        }

        public async Task<Result<List<Mantenimientos>>> GetList(Expression<Func<Mantenimientos, bool>> criterio)
        {
            await using var contexto = await contextFactory.CreateDbContextAsync();

            var lista = await contexto.Mantenimientos
                .AsNoTracking()
                .Include(m => m.Inspeccion)
                .Include(m => m.UsuarioResponsable)
                .Include(m => m.Detalles)
                    .ThenInclude(d => d.Casillero)
                .Where(criterio)
                .OrderByDescending(m => m.FechaRegistro)
                .ToListAsync();

            return Result.Success(lista);
        }

        public async Task<Result> Eliminar(int mantenimientoId)
        {
            await using var contexto = await contextFactory.CreateDbContextAsync();

            var mantenimiento = await contexto.Mantenimientos
                .FirstOrDefaultAsync(m => m.MantenimientoId == mantenimientoId);

            if (mantenimiento == null)
            {
                return Result.Failure(new Error(
                    "Mantenimiento no encontrado",
                    "El mantenimiento indicado no existe."));
            }

            if (mantenimiento.Estado == EstadoMantenimiento.Finalizado)
            {
                return Result.Failure(new Error(
                    "Mantenimiento finalizado",
                    "No se puede eliminar un mantenimiento finalizado."));
            }

            contexto.Mantenimientos.Remove(mantenimiento);
            await contexto.SaveChangesAsync();

            return Result.Success();
        }
    }
}
