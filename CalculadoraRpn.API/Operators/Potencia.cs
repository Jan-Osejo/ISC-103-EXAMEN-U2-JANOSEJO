namespace CalculadoraRpn.API.Operators
{
    public class Potencia : OperadorBase
    {
        public Potencia() : base("^", "Potencia") { }

        public override decimal Aplicar(decimal izquierdo, decimal derecho)
        {
            if (derecho == 0) return 1;
            if (izquierdo == 0 && derecho < 0)
                throw new DivideByZeroException("Cero con exponente negativo implica división entre cero.");
            if (izquierdo < 0 && derecho != decimal.Truncate(derecho))
                throw new ArithmeticException("La base negativa requiere un exponente entero.");

            decimal factor = derecho < 0 ? 1 / izquierdo : izquierdo;
            decimal exponente = decimal.Abs(derecho);
            decimal entero = decimal.Truncate(exponente);
            decimal fraccion = exponente - entero;
            decimal resultado = 1;
            decimal raiz = factor;

            // La parte entera se calcula por cuadrados sucesivos.
            while (entero > 0)
            {
                if (entero % 2 == 1) resultado *= factor;
                entero = decimal.Truncate((entero - entero % 2) / 2);
                if (entero > 0) factor *= factor;
            }

            // Cada cifra binaria de la fracción representa una raíz sucesiva.
            while (fraccion > 0 && raiz != 1 && raiz != 0)
            {
                raiz = RaizCuadrada(raiz);
                fraccion *= 2;
                if (fraccion >= 1)
                {
                    resultado *= raiz;
                    fraccion -= 1;
                }
                if (decimal.Abs(raiz - 1) <= 0.0000000000000000000000000001m) break;
            }
            return izquierdo == 0 ? 0 : resultado;
        }

        private static decimal RaizCuadrada(decimal valor)
        {
            decimal anterior = valor >= 1 ? valor : 1;
            for (int i = 0; i < 120; i++)
            {
                decimal siguiente = anterior / 2 + (valor / anterior) / 2;
                if (siguiente == anterior) break;
                anterior = siguiente;
            }
            return anterior;
        }
    }
}
