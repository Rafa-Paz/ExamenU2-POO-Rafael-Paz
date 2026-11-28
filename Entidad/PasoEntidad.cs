namespace CalculadoraRPN.Entities;

public class PasoEntity : BaseEntity
{
    public int Orden { get; set; }

    public string Token { get; set; } = string.Empty;

    public string EstadoPila { get; set; } = "[]";

    public Guid OperacionId { get; set; }

    public OperacionEntity Operacion { get; set; } = null!;
}