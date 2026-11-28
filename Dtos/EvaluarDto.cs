using System.ComponentModel.DataAnnotations;

namespace CalculadoraRPN.Dtos;

public class EvaluarDto
{
    [Required(ErrorMessage = "La expresión es obligatoria.")]
    [MaxLength(200, ErrorMessage = "La expresión no puede superar 200 caracteres.")]
    public string Expresion { get; set; } = string.Empty;
}