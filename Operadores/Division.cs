namespace CalculadoraRPN.Operators
{
    public class Division : OperadorBase
    {
        public Division() : base("/", "División")
        {
        }

        public override decimal Aplicar(decimal izquierdo, decimal derecho)
        {
            if (derecho == 0)
            {
                throw new DivideByZeroException(
                    "No se permite dividir entre cero.");
            }

            return izquierdo / derecho;
        }

        public override string ObtenerDescripcion()
        {
            return "Divide dos números decimales. El divisor no puede ser cero.";
        }
    }
}