namespace CalculadoraRPN.Dtos;

public record PasoDto(
    int Orden,
    string Token,
    decimal[] EstadoPila
);