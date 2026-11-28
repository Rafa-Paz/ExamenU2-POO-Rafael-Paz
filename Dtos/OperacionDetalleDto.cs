namespace CalculadoraRPN.Dtos;

public record OperacionDetalleDto(
    Guid Id,
    DateTime FechaCreacion,
    string Expresion,
    decimal? Resultado,
    bool EsValida,
    string? MensajeError,
    List<PasoDto> Pasos
);