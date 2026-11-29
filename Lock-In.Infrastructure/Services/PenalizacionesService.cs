
using Aplicada1.Core;
using Lock_In.Core.DTO;
using Lock_In.Core.Enums;
using Lock_In.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Lock_In.Infrastructure.Services
{
    public class PenalizacionesService(
        IDbContextFactory<Contexto> contextFactory,
        RegistroApiClient registroApi

    )
    {
        public async Task<Result<PenalizacionConsultaDto?>> Buscar(
            int perdidaLlaveId)
        {
            await using var contexto =
                await contextFactory.CreateDbContextAsync();

            var penalizacion = await contexto.PerdidasLlaves
                .AsNoTracking()
                .Where(p => p.PerdidaLlaveId == perdidaLlaveId)
                .Select(p => new PenalizacionConsultaDto
                {
                    PerdidaLlaveId = p.PerdidaLlaveId,
                    PenalizacionRegistroId = p.PenalizacionRegistroId,
                    Matricula = p.Estudiante.Matricula,
                    NumeroPerdida = p.NumeroPerdida,
                    Monto = p.Monto,
                    FechaRegistro = p.FechaRegistro,
                    EstadoRegistro = p.EstadoRegistro,
                    FechaPagoRegistro = p.FechaPagoRegistro,
                    FechaAnulacionRegistro = p.FechaAnulacionRegistro,
                    EnviadaRegistro = p.EnviadaRegistro,
                    UltimaConsultaRegistro = p.UltimaConsultaRegistro
                })
                .FirstOrDefaultAsync();

            return Result.Success(penalizacion);
        }

        public async Task<Result<List<PenalizacionConsultaDto>>> GetList(
            Expression<Func<PenalizacionConsultaDto, bool>> criterio)
        {
            await using var contexto =
                await contextFactory.CreateDbContextAsync();

            var lista = await contexto.PerdidasLlaves
                .AsNoTracking()
                .Select(p => new PenalizacionConsultaDto
                {
                    PerdidaLlaveId = p.PerdidaLlaveId,
                    PenalizacionRegistroId = p.PenalizacionRegistroId,
                    Matricula = p.Estudiante.Matricula,
                    NumeroPerdida = p.NumeroPerdida,
                    Monto = p.Monto,
                    FechaRegistro = p.FechaRegistro,
                    EstadoRegistro = p.EstadoRegistro,
                    FechaPagoRegistro = p.FechaPagoRegistro,
                    FechaAnulacionRegistro = p.FechaAnulacionRegistro,
                    EnviadaRegistro = p.EnviadaRegistro,
                    UltimaConsultaRegistro = p.UltimaConsultaRegistro
                })
                .Where(criterio)
                .OrderByDescending(p => p.FechaRegistro)
                .ToListAsync();

            return Result.Success(lista);
        }
    

    
        public async Task<Result> ActualizarEstadoAsync(int perdidaLlaveId)
        {
            await using var contexto =
                await contextFactory.CreateDbContextAsync();

            var perdida = await contexto.PerdidasLlaves
                .FirstOrDefaultAsync(p => p.PerdidaLlaveId == perdidaLlaveId);

            if (perdida is null)
            {
                return Result.Failure(new Error(
                    "Penalización no encontrada",
                    "La pérdida de llave indicada no existe."));
            }

            if (!perdida.EnviadaRegistro ||
                !perdida.PenalizacionRegistroId.HasValue)
            {
                return Result.Failure(new Error(
                    "Penalización sin enviar",
                    "La penalización todavía no ha sido registrada en Registro.API."));
            }

            try
            {
                var respuesta = await registroApi.ConsultarPenalizacionAsync(
                    perdida.PenalizacionRegistroId.Value);

                if (respuesta is null ||
                    respuesta.Id != perdida.PenalizacionRegistroId.Value ||
                    respuesta.OrigenId != perdida.OrigenId)
                {
                    return Result.Failure(new Error(
                        "Inconsistencia de datos",
                        "La penalización recibida no coincide con el registro local."));
                }

                if (!Enum.IsDefined(
                    typeof(EstadoPenalizacionRegistro),
                    respuesta.Estado))
                {
                    return Result.Failure(new Error(
                        "Estado desconocido",
                        "Registro.API devolvió un estado de penalización no válido."));
                }

                perdida.EstadoRegistro =
                    (EstadoPenalizacionRegistro)respuesta.Estado;

                perdida.FechaPagoRegistro = respuesta.FechaPago;
                perdida.FechaAnulacionRegistro = respuesta.FechaAnulacion;
                perdida.UltimaConsultaRegistro = DateTime.UtcNow;

                await contexto.SaveChangesAsync();

                return Result.Success();
            }
            catch (HttpRequestException)
            {
                return Result.Failure(new Error(
                    "Error de comunicación",
                    "No fue posible comunicarse con Registro.API."));
            }
            catch (TaskCanceledException)
            {
                return Result.Failure(new Error(
                    "Tiempo de espera agotado",
                    "Registro.API no respondió dentro del tiempo establecido."));
            }
        }


    }
}