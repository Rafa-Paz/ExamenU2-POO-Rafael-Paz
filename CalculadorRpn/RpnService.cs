using System.Globalization;
using CalculadoraRPN.Models;
using CalculadoraRPN.Operators;

namespace CalculadoraRPN.Services
{
    public class RpnService : IRpnService
    {
        private readonly IEnumerable<IOperador> _operators;

        public RpnService(IEnumerable<IOperador> operators)
        {
            _operators = operators;
        }

        public IEnumerable<IOperador> GetOperators()
        {
            return _operators;
        }

        public RpnResult Evaluate(string expression)
        {
            var response = new RpnResult();

            try
            {
                if (string.IsNullOrWhiteSpace(expression))
                {
                    response.IsValid = false;
                    response.ErrorMessage = "La expresión está vacía.";
                    return response;
                }

                var stack = new Stack<decimal>();

                string[] tokens = expression.Split(
                    ' ',
                    StringSplitOptions.RemoveEmptyEntries);

                foreach (string token in tokens)
                {
                    
                    if (decimal.TryParse(
                        token,
                        NumberStyles.Any,
                        CultureInfo.InvariantCulture,
                        out decimal number))
                    {
                        stack.Push(number);

                        response.Steps.Add(new RpnStep
                        {
                            Token = token,
                            Stack = stack.Reverse().ToList()
                        });

                        continue;
                    }

                    IOperador? operatorFound =
                        _operators.FirstOrDefault(o => o.Simbolo == token);

                    if (operatorFound == null)
                    {
                        response.IsValid = false;
                        response.ErrorMessage =
                            $"Token desconocido: '{token}'.";

                        return response;
                    }

                    if (stack.Count < 2)
                    {
                        response.IsValid = false;
                        response.ErrorMessage =  $" insuficientes para '{token}'.";

                        return response;
                    }

                    decimal right = stack.Pop();
                    decimal left = stack.Pop();

                    decimal result =
                        operatorFound.Aplicar(left, right);

                    stack.Push(result);

                    response.Steps.Add(new RpnStep
                    {
                        Token = token,
                        Stack = stack.Reverse().ToList()
                    });
                }

                if (stack.Count != 1)
                {
                    response.IsValid = false;
                    response.ErrorMessage = "Existen valores sobrantes en la pila.";

                    return response;
                }

                response.IsValid = true;
                response.Result = stack.Pop();

                return response;
            }
            catch (DivideByZeroException ex)
            {
                response.IsValid = false;
                response.ErrorMessage = ex.Message;
                return response;
            }
            catch (Exception ex)
            {
                response.IsValid = false;
                response.ErrorMessage = ex.Message;
                return response;
            }
        }
    }
}