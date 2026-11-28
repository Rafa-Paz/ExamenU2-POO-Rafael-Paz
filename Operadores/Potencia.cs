namespace CalculadoraRPN.Operators
{
    public class Potencia : OperadorBase
    {
        public Potencia() : base("^", "Potencia")
        {
        }

        public override decimal Aplicar(decimal izquierdo, decimal derecho)
        {
            return (decimal)Math.Pow(
                (double)izquierdo,
                (double)derecho);
        }
    }
}