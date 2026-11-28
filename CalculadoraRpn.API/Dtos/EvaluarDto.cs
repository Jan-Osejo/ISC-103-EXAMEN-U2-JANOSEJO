using System.ComponentModel.DataAnnotations;

namespace CalculadoraRpn.API.Dtos
{
    public class EvaluarDto
    {
        [Required(ErrorMessage = "La expresión es obligatoria.")]
        [MaxLength(200, ErrorMessage = "La expresión admite un máximo de 200 caracteres.")]
        public string Expresion { get; set; } = string.Empty;
    }
}
