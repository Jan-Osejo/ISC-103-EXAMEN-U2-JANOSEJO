using System.Globalization;
using CalculadoraRpn.API.Dtos;
using CalculadoraRpn.API.Operators;

namespace CalculadoraRpn.API.Services
{
    public class RpnService : IRpnService
    {
        private readonly List<IOperador> _operadores;

        public RpnService(IEnumerable<IOperador> operadores)
        {
            _operadores = operadores.ToList();
        }

        public List<IOperador> ObtenerOperadores()
        {
            return _operadores.ToList();
        }

        public Evaluacion Evaluar(string expresion)
        {
            var evaluacion = new Evaluacion();
            if (string.IsNullOrWhiteSpace(expresion))
            {
                evaluacion.Error = "La expresión está vacía.";
                return evaluacion;
            }

            var pila = new Stack<decimal>();
            var formato = CultureInfo.InvariantCulture;
            var estilo = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
            foreach (string token in expresion.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (decimal.TryParse(token, estilo, formato, out decimal numero))
                {
                    pila.Push(numero);
                }
                else
                {
                    var operador = _operadores.FirstOrDefault(o => o.Simbolo == token);
                    if (operador == null)
                        evaluacion.Error = $"Token desconocido: {token}.";
                    else if (pila.Count < 2)
                        evaluacion.Error = $"Operandos insuficientes para {token}.";
                    else
                    {
                        decimal derecho = pila.Pop();
                        decimal izquierdo = pila.Peek();
                        try
                        {
                            decimal resultado = operador.Aplicar(izquierdo, derecho);
                            pila.Pop();
                            pila.Push(resultado);
                        }
                        catch (ArithmeticException error)
                        {
                            // La operación falló. Se conserva la pila anterior al intento.
                            pila.Push(derecho);
                            evaluacion.Error = error is OverflowException
                                ? "El cálculo excede el rango de decimal." : error.Message;
                        }
                    }
                }

                evaluacion.Pasos.Add(new PasoDto
                {
                    Orden = evaluacion.Pasos.Count + 1,
                    Token = token,
                    Pila = string.Join(" ", pila.Reverse().Select(valor => valor.ToString(formato)))
                });
                if (evaluacion.Error != null) return evaluacion;
            }

            if (pila.Count == 1)
                evaluacion.Resultado = pila.Pop();
            else
                evaluacion.Error = "Hay valores sobrantes en la pila.";
            return evaluacion;
        }
    }
}
