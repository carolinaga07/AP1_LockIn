using System.ComponentModel.DataAnnotations;
using Registro.API.Contracts;
using Registro.API.Services;

namespace Registro.API.Endpoints;

public static class PenalizacionesEndpoints
{
    public static IEndpointRouteBuilder MapPenalizacionesEndpoints(
        this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/penalizaciones")
            .WithTags("Penalizaciones");

        grupo.MapPost("/", Crear)
            .WithName("CrearPenalizacion")
            .Produces<PenalizacionRespuestaDto>(201)
            .Produces<PenalizacionRespuestaDto>(200)
            .Produces(400)
            .Produces(409);

        grupo.MapGet("/", Obtener)
            .WithName("ObtenerPenalizaciones");

        grupo.MapGet("/{id:int}", Buscar)
            .WithName("BuscarPenalizacion")
            .Produces(404);

        grupo.MapGet("/estudiante/{matricula}", PorMatricula)
            .WithName("PenalizacionesPorMatricula");

        grupo.MapPatch("/{id:int}/pagar", Pagar)
            .WithName("PagarPenalizacion")
            .Produces(404)
            .Produces(409);

        grupo.MapPatch("/{id:int}/anular", Anular)
            .WithName("AnularPenalizacion")
            .Produces(400)
            .Produces(404)
            .Produces(409);

        return app;
    }

    private static async Task<IResult> Crear(
        CrearPenalizacionDto dto,
        IPenalizacionesService service,
        CancellationToken cancellationToken)
    {
        var errores = Validar(dto);

        if (errores.Count > 0)
            return Results.ValidationProblem(errores);

        if (dto.OrigenId == Guid.Empty)
        {
            return Results.BadRequest(new
            {
                mensaje = "OrigenId no puede estar vacío."
            });
        }

        var resultado = await service.CrearAsync(
            dto, cancellationToken);

        if (resultado.Estado == ResultadoOperacion.Conflicto)
            return Results.Conflict(new
            {
                mensaje = resultado.Mensaje
            });

        if (resultado.Estado == ResultadoOperacion.Error)
            return Results.BadRequest(new
            {
                mensaje = resultado.Mensaje
            });

        var datos = resultado.Datos!;

        if (!resultado.Creado)
            return Results.Ok(datos);

        return Results.Created(
            $"/api/penalizaciones/{datos.Id}",
            datos);
    }

    private static async Task<IResult> Obtener(
        IPenalizacionesService service,
        CancellationToken cancellationToken)
    {
        var datos = await service.ObtenerAsync(
            cancellationToken);

        return Results.Ok(datos);
    }

    private static async Task<IResult> Buscar(
        int id,
        IPenalizacionesService service,
        CancellationToken cancellationToken)
    {
        var dato = await service.BuscarAsync(
            id, cancellationToken);

        return dato is null
            ? Results.NotFound()
            : Results.Ok(dato);
    }

    private static async Task<IResult> PorMatricula(
        string matricula,
        IPenalizacionesService service,
        CancellationToken cancellationToken)
    {
        var datos = await service.PorMatriculaAsync(
            matricula, cancellationToken);

        return Results.Ok(datos);
    }

    private static async Task<IResult> Pagar(
        int id,
        IPenalizacionesService service,
        CancellationToken cancellationToken)
    {
        var resultado = await service.PagarAsync(
            id, cancellationToken);

        return ConvertirResultado(resultado);
    }

    private static async Task<IResult> Anular(
        int id,
        AnularPenalizacionDto dto,
        IPenalizacionesService service,
        CancellationToken cancellationToken)
    {
        var errores = Validar(dto);

        if (errores.Count > 0)
            return Results.ValidationProblem(errores);

        var resultado = await service.AnularAsync(
            id, dto.Motivo, cancellationToken);

        return ConvertirResultado(resultado);
    }

    private static IResult ConvertirResultado(
        ResultadoServicio<PenalizacionRespuestaDto> resultado)
    {
        return resultado.Estado switch
        {
            ResultadoOperacion.Exito =>
                Results.Ok(resultado.Datos),

            ResultadoOperacion.NoEncontrado =>
                Results.NotFound(new
                {
                    mensaje = "Penalización no encontrada."
                }),

            ResultadoOperacion.Conflicto =>
                Results.Conflict(new
                {
                    mensaje = resultado.Mensaje
                }),

            _ => Results.BadRequest(new
            {
                mensaje = resultado.Mensaje
            })
        };
    }

    private static Dictionary<string, string[]> Validar<T>(
        T modelo)
    {
        var resultados = new List<ValidationResult>();
        var contexto = new ValidationContext(modelo!);

        Validator.TryValidateObject(
            modelo!,
            contexto,
            resultados,
            validateAllProperties: true);

        return resultados
            .SelectMany(r =>
                (r.MemberNames.Any()
                    ? r.MemberNames
                    : new[] { "General" })
                .Select(nombre => new
                {
                    Nombre = nombre,
                    Mensaje = r.ErrorMessage ?? "Valor inválido."
                }))
            .GroupBy(x => x.Nombre)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => x.Mensaje).ToArray());
    }
}