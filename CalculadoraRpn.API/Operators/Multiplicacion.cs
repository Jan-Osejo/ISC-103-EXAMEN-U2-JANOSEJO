namespace CalculadoraRpn.API.Operators
{
    public class Multiplicacion : OperadorBase
    {
        public Multiplicacion() : base("*", "Multiplicación") { }

        public override decimal Aplicar(decimal izquierdo, decimal derecho)
        {
            return izquierdo * derecho;
        }
    }
}
