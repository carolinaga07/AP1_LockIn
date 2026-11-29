using Microsoft.EntityFrameworkCore;
using Registro.API.Contracts;
using Registro.API.Data;
using Registro.API.Models;
using Microsoft.Data.Sqlite;

namespace Registro.API.Services;

public class PenalizacionesService : IPenalizacionesService
{
    private readonly RegistroDbContext _context;

    public PenalizacionesService(RegistroDbContext context)
    {
        _context = context;
    }

    public async Task<ResultadoServicio<PenalizacionRespuestaDto>>
        CrearAsync(
            CrearPenalizacionDto dto,
            CancellationToken cancellationToken = default)
    {
        if (dto.OrigenId == Guid.Empty)
        {
            return new(
                ResultadoOperacion.Error,
                Mensaje: "OrigenId es obligatorio.");
        }

        var existente = await _context.Penalizaciones
            .AsNoTracking()
            .FirstOrDefaultAsync(
                p => p.OrigenId == dto.OrigenId,
                cancellationToken);

        if (existente is not null)
            return CompararExistente(existente, dto);

        var penalizacion = new Penalizacion
        {
            OrigenId = dto.OrigenId,
            Matricula = dto.Matricula.Trim(),
            Motivo = dto.Motivo.Trim(),
            NumeroPerdida = dto.NumeroPerdida,
            Monto = dto.Monto,
            Moneda = dto.Moneda,
            Estado = EstadoPenalizacion.Pendiente,
            FechaCreacion = DateTimeOffset.UtcNow
        };

        _context.Penalizaciones.Add(penalizacion);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
          when (ex.InnerException is SqliteException sqlite &&
           sqlite.SqliteErrorCode == 19 &&
           sqlite.SqliteExtendedErrorCode == 2067)
        {
            // Otra solicitud pudo insertar el mismo OrigenId.
            _context.Entry(penalizacion).State =
                EntityState.Detached;

            var duplicado = await _context.Penalizaciones
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    p => p.OrigenId == dto.OrigenId,
                    cancellationToken);

            if (duplicado is not null)
                return CompararExistente(duplicado, dto);

            throw;
        }

        return new(
            ResultadoOperacion.Exito,
            penalizacion.ToDto(),
            Creado: true);
    }

    private static ResultadoServicio<PenalizacionRespuestaDto>
        CompararExistente(
            Penalizacion existente,
            CrearPenalizacionDto dto)
    {
        bool iguales =
            existente.Matricula == dto.Matricula.Trim() &&
            existente.Motivo == dto.Motivo.Trim() &&
            existente.NumeroPerdida == dto.NumeroPerdida &&
            existente.Monto == dto.Monto &&
            existente.Moneda == dto.Moneda;

        if (!iguales)
        {
            return new(
                ResultadoOperacion.Conflicto,
                Mensaje: "OrigenId ya existe con datos diferentes.");
        }

        return new(
            ResultadoOperacion.Exito,
            existente.ToDto(),
            Creado: false);
    }

    public async Task<List<PenalizacionRespuestaDto>> ObtenerAsync(
     CancellationToken cancellationToken = default)
    {
        var penalizaciones = await _context.Penalizaciones
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return penalizaciones
            .OrderByDescending(p => p.FechaCreacion)
            .Select(p => p.ToDto())
            .ToList();
    }

    public async Task<PenalizacionRespuestaDto?> BuscarAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var penalizacion = await _context.Penalizaciones
            .AsNoTracking()
            .FirstOrDefaultAsync(
                p => p.Id == id,
                cancellationToken);

        return penalizacion?.ToDto();
    }

    public async Task<List<PenalizacionRespuestaDto>>
        PorMatriculaAsync(
            string matricula,
            CancellationToken cancellationToken = default)
    {
        var penalizaciones = await _context.Penalizaciones
         .AsNoTracking()
         .Where(p => p.Matricula == matricula)
         .ToListAsync(cancellationToken);

        return penalizaciones
            .OrderByDescending(p => p.FechaCreacion)
            .Select(p => p.ToDto())
            .ToList();
    }

    public async Task<ResultadoServicio<PenalizacionRespuestaDto>>
        PagarAsync(
            int id,
            CancellationToken cancellationToken = default)
    {
        // Actualización condicional para evitar transiciones
        // incompatibles ante solicitudes simultáneas.
        var fecha = DateTimeOffset.UtcNow;

        int actualizados = await _context.Penalizaciones
            .Where(p => p.Id == id &&
                p.Estado == EstadoPenalizacion.Pendiente)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(
                        p => p.Estado,
                        EstadoPenalizacion.Pagada)
                    .SetProperty(p => p.FechaPago, fecha),
                cancellationToken);

        var actual = await BuscarAsync(id, cancellationToken);

        if (actual is null)
            return new(ResultadoOperacion.NoEncontrado);

        if (actualizados == 0 &&
            actual.Estado != EstadoPenalizacion.Pagada)
        {
            return new(
                ResultadoOperacion.Conflicto,
                Mensaje: "No se puede pagar una penalización anulada.");
        }

        return new(ResultadoOperacion.Exito, actual);
    }

    public async Task<ResultadoServicio<PenalizacionRespuestaDto>>
        AnularAsync(
            int id,
            string motivo,
            CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(motivo))
        {
            return new(
                ResultadoOperacion.Error,
                Mensaje: "Debe indicar el motivo de anulación.");
        }

        var fecha = DateTimeOffset.UtcNow;
        motivo = motivo.Trim();

        int actualizados = await _context.Penalizaciones
            .Where(p => p.Id == id &&
                p.Estado == EstadoPenalizacion.Pendiente)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(
                        p => p.Estado,
                        EstadoPenalizacion.Anulada)
                    .SetProperty(
                        p => p.FechaAnulacion, fecha)
                    .SetProperty(
                        p => p.MotivoAnulacion, motivo),
                cancellationToken);

        var actual = await BuscarAsync(id, cancellationToken);

        if (actual is null)
            return new(ResultadoOperacion.NoEncontrado);

        if (actualizados == 0)
        {
            return new(
                ResultadoOperacion.Conflicto,
                Mensaje: "Solo pueden anularse penalizaciones pendientes.");
        }

        return new(ResultadoOperacion.Exito, actual);
    }
}