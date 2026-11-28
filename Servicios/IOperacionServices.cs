using CalculadoraRPN.Entities;

namespace CalculadoraRPN.Services;

public record ResultadoServicio<T>(
    int Status,
    string Message,
    T? Data
);

public interface IOperacionService
{
    Task<ResultadoServicio<OperacionEntity>>
        EvaluarAsync(string expresion);

    Task<ResultadoServicio<List<OperacionEntity>>>
        ListarAsync();

    Task<ResultadoServicio<OperacionEntity>>
        ObtenerAsync(Guid id);

    Task<ResultadoServicio<object>>
        EliminarAsync(Guid id);
}