namespace CalculadoraRpn.API.Operators
{
    public interface IOperador
    {
        string Simbolo { get; }
        string Nombre { get; }
        decimal Aplicar(decimal izquierdo, decimal derecho);
        string Describir();
    }
}
