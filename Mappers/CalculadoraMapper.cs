using System.Text.Json;
using CalculadoraRPN.Dtos;
using CalculadoraRPN.Entities;
using CalculadoraRPN.Operators;

namespace CalculadoraRPN.Mappers;

public static class CalculadoraMapper
{
    public static OperacionDto ToDto(OperacionEntity o)
    {
        return new OperacionDto(
            o.Id,
            o.FechaCreacion,
            o.Expresion,
            o.Resultado,
            o.EsValida,
            o.MensajeError
        );
    }

    public static OperacionDetalleDto ToDetalle(OperacionEntity o)
    {
        return new OperacionDetalleDto(
            o.Id,
            o.FechaCreacion,
            o.Expresion,
            o.Resultado,
            o.EsValida,
            o.MensajeError,
            o.Pasos.OrderBy(p => p.Orden)
                .Select(p => new PasoDto(
                    p.Orden,
                    p.Token,
                    JsonSerializer.Deserialize<decimal[]>(
                        p.EstadoPila
                    ) ?? Array.Empty<decimal>()
                )).ToList()
        );
    }

    public static OperadorDto ToOperador(IOperador o)
    {
        return new OperadorDto(
            o.Simbolo,
            o.Nombre,
            o.ObtenerDescripcion()
        );
    }
}