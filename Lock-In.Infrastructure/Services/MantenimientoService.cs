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
            if (mantenimiento.CasilleroId <= 0)
            {
                return Result.Failure(new Error(
                    "Casillero inválido",
                    "Debe seleccionar un casillero válido."));
            }

            if (string.IsNullOrWhiteSpace(mantenimiento.UsuarioId))
            {
                return Result.Failure(new Error(
                    "Usuario requerido",
                    "Debe indicar el usuario responsable del mantenimiento."));
            }

            if (string.IsNullOrWhiteSpace(mantenimiento.Motivo))
            {
                return Result.Failure(new Error(
                    "Motivo requerido",
                    "Debe indicar el motivo del mantenimiento."));
            }

            await using var contexto = await contextFactory.CreateDbContextAsync();

            var casilleroExiste = await contexto.Casilleros
                .AnyAsync(c => c.CasilleroId == mantenimiento.CasilleroId);

            if (!casilleroExiste)
            {
                return Result.Failure(new Error(
                    "Casillero no encontrado",
                    "El casillero indicado no existe."));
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
                    if (!mantenimiento.ReparacionExitosa.HasValue)
                    {
                        return Result.Failure(new Error(
                            "Resultado requerido",
                            "Debe indicar si la reparación fue exitosa al finalizar el mantenimiento."));
                    }

                    mantenimiento.FechaFinalizacion ??= DateTime.UtcNow;
                }

                contexto.Mantenimientos.Add(mantenimiento);
                var guardado = await contexto.SaveChangesAsync();

                if (guardado <= 0)
                {
                    return Result.Failure(new Error(
                        "Error al guardar",
                        "No se pudo registrar el mantenimiento."));
                }

                if (mantenimiento.Estado == EstadoMantenimiento.Finalizado && mantenimiento.ReparacionExitosa == true)
                {
                    var resultadoRehabilitacion = await RehabilitarCasilleroInterno(contexto, mantenimiento.CasilleroId);
                    if (!resultadoRehabilitacion.IsSuccess)
                    {
                        return resultadoRehabilitacion;
                    }
                }

                await transaccion.CommitAsync();
                return Result.Success();
            }

            var existente = await contexto.Mantenimientos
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

            existente.CasilleroId = mantenimiento.CasilleroId;
            existente.InspeccionId = mantenimiento.InspeccionId;
            existente.UsuarioId = mantenimiento.UsuarioId;
            existente.Motivo = mantenimiento.Motivo.Trim();
            existente.DescripcionTrabajo = mantenimiento.DescripcionTrabajo?.Trim();
            existente.Observaciones = mantenimiento.Observaciones?.Trim();
            existente.ReparacionExitosa = mantenimiento.ReparacionExitosa;

            if (existente.Estado == EstadoMantenimiento.Pendiente &&
                mantenimiento.Estado == EstadoMantenimiento.EnProceso &&
                !existente.FechaInicio.HasValue)
            {
                existente.FechaInicio = mantenimiento.FechaInicio ?? DateTime.UtcNow;
            }

            existente.Estado = mantenimiento.Estado;

            if (existente.Estado == EstadoMantenimiento.Finalizado)
            {
                if (!existente.ReparacionExitosa.HasValue)
                {
                    return Result.Failure(new Error(
                        "Resultado requerido",
                        "Debe indicar si la reparación fue exitosa al finalizar el mantenimiento."));
                }

                existente.FechaFinalizacion = mantenimiento.FechaFinalizacion ?? DateTime.UtcNow;
            }

            await contexto.SaveChangesAsync();

            if (existente.Estado == EstadoMantenimiento.Finalizado && existente.ReparacionExitosa == true)
            {
                var resultadoRehabilitacion = await RehabilitarCasilleroInterno(contexto, existente.CasilleroId);
                if (!resultadoRehabilitacion.IsSuccess)
                {
                    return resultadoRehabilitacion;
                }
            }

            await transaccion.CommitAsync();
            return Result.Success();
        }

        private static async Task<Result> RehabilitarCasilleroInterno(Contexto contexto, int casilleroId)
        {
            var casillero = await contexto.Casilleros
                .Include(c => c.Llave)
                .Include(c => c.Asignaciones)
                .FirstOrDefaultAsync(c => c.CasilleroId == casilleroId);

            if (casillero == null)
            {
                return Result.Failure(new Error("Casillero no encontrado", "El casillero indicado no existe."));
            }

            if (casillero.Estado != EstadoCasillero.Inaccesible)
            {
                return Result.Failure(new Error(
                    "Estado inválido",
                    "Solo se pueden rehabilitar casilleros que se encuentren inaccesibles."));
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
                        "El casillero no puede rehabilitarse mientras su llave esté perdida, deteriorada o inactiva."));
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
            await contexto.SaveChangesAsync();

            return Result.Success();
        }

        public async Task<Result<Mantenimientos?>> Buscar(int mantenimientoId)
        {
            await using var contexto = await contextFactory.CreateDbContextAsync();

            var mantenimiento = await contexto.Mantenimientos
                .AsNoTracking()
                .Include(m => m.Casillero)
                .Include(m => m.Inspeccion)
                .Include(m => m.UsuarioResponsable)
                .FirstOrDefaultAsync(m => m.MantenimientoId == mantenimientoId);

            return Result.Success(mantenimiento);
        }

        public async Task<Result<List<Mantenimientos>>> GetList(Expression<Func<Mantenimientos, bool>> criterio)
        {
            await using var contexto = await contextFactory.CreateDbContextAsync();

            var lista = await contexto.Mantenimientos
                .AsNoTracking()
                .Include(m => m.Casillero)
                .Include(m => m.Inspeccion)
                .Include(m => m.UsuarioResponsable)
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
