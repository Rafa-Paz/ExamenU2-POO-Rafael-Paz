using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using CalculadoraRPN.Entities;
using CalculadoraRPN.Database;


namespace CalculadoraRPN.Services;

public sealed class OperacionService(
    CalculadoraDbContext db,
    IRpnService rpn) : IOperacionService
{
    public async Task<ResultadoServicio<OperacionEntity>>
        EvaluarAsync(string expresion)
    {
        var r = rpn.Evaluate(expresion);

        var op = new OperacionEntity
        {
            Expresion = expresion,
            Resultado = r.Result,
            EsValida = r.IsValid,
            MensajeError = r.ErrorMessage
        };

        op.Pasos = r.Steps.Select((p, i) => new PasoEntity
        {
            Orden = i + 1,
            Token = p.Token,
            EstadoPila = JsonSerializer.Serialize(p.Stack),
            OperacionId = op.Id
        }).ToList();

        db.Operaciones.Add(op);

        await db.SaveChangesAsync();

        return new(
            r.IsValid ? 200 : 400,
            r.ErrorMessage ?? "Evaluación correcta.",
            op
        );
    }

    public async Task<ResultadoServicio<List<OperacionEntity>>>
        ListarAsync()
    {
        return new(
            200,
            "Historial de operaciones.",
            await db.Operaciones
                .AsNoTracking()
                .OrderByDescending(o => o.FechaCreacion)
                .ToListAsync()
        );
    }

    public async Task<ResultadoServicio<OperacionEntity>>
        ObtenerAsync(Guid id)
    {
        var op = await db.Operaciones
            .AsNoTracking()
            .Include(o => o.Pasos)
            .FirstOrDefaultAsync(o => o.Id == id);

        return op is null
            ? new(404, "Operación no encontrada.", null)
            : new(200, "Operación encontrada.", op);
    }

    public async Task<ResultadoServicio<object>>
        EliminarAsync(Guid id)
    {
        var op = await db.Operaciones.FindAsync(id);

        if (op is null)
            return new(
                404,
                "Operación no encontrada.",
                null
            );

        db.Operaciones.Remove(op);

        await db.SaveChangesAsync();

        return new(200, "Operación eliminada.", null);
    }
}