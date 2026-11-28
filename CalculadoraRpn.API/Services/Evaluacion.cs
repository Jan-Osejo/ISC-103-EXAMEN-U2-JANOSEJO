using CalculadoraRpn.API.Dtos;

namespace CalculadoraRpn.API.Services
{
    public class Evaluacion
    {
        public bool EsValida => Error == null;
        public decimal? Resultado { get; set; }
        public string? Error { get; set; }
        public List<PasoDto> Pasos { get; set; } = new List<PasoDto>();
    }
}
