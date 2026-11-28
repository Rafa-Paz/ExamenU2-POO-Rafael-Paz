namespace CalculadoraRPN.Dtos;

public record OperacionDto(
    Guid Id,
    DateTime FechaCreacion,
    string Expresion,
    decimal? Resultado,
    bool EsValida,
    string? MensajeError
);