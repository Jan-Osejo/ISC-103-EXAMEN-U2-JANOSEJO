namespace CalculadoraRpn.API.Operators
{
    public class Division : OperadorBase
    {
        public Division() : base("/", "División") { }

        public override decimal Aplicar(decimal izquierdo, decimal derecho)
        {
            if (derecho == 0)
                throw new DivideByZeroException("División entre cero.");

            return izquierdo / derecho;
        }

        public override string Describir()
        {
            return "División (/). El divisor debe ser distinto de cero.";
        }
    }
}
