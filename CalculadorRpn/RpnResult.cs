namespace CalculadoraRPN.Models
{
    public class RpnResult
    {
        public bool IsValid { get; set; }

        public decimal? Result { get; set; }

        public string? ErrorMessage { get; set; }

        public List<RpnStep> Steps { get; set; } = new();
    }
}