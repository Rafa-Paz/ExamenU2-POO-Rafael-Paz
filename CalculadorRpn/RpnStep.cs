namespace CalculadoraRPN.Models
{
    public class RpnStep
    {
        public string Token { get; set; } = string.Empty;

        public List<decimal> Stack { get; set; } = new();
    }
}