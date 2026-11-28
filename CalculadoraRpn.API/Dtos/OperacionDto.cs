namespace CalculadoraRpn.API.Dtos
{
    public class OperacionDto
    {
        public Guid Id { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string Expresion { get; set; } = string.Empty;
        public decimal? Resultado { get; set; }
        public bool EsValida { get; set; }
        public string? Error { get; set; }
    }
}
