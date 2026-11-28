namespace CalculadoraRPN.Dtos;

public record ResponseDto<T>(
    int Status,
    string Message,
    T? Data
);