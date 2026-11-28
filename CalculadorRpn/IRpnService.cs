using CalculadoraRPN.Models;
using CalculadoraRPN.Operators;

namespace CalculadoraRPN.Services
{
    public interface IRpnService
    {
        RpnResult Evaluate(string expression);

        IEnumerable<IOperador> GetOperators();
    }
}