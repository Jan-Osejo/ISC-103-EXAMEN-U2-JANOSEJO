namespace CalculadoraRpn.API.Operators
{
    public abstract class OperadorBase : IOperador
    {
        public string Simbolo { get; }
        public string Nombre { get; }

        protected OperadorBase(string simbolo, string nombre)
        {
            Simbolo = simbolo;
            Nombre = nombre;
        }

        public abstract decimal Aplicar(decimal izquierdo, decimal derecho);

        public virtual string Describir()
        {
            return $"{Nombre} ({Simbolo})";
        }
    }
}
