using CalculadoraRpn.API.Operators;

namespace CalculadoraRpn.API.Services
{
    public interface IRpnService
    {
        Evaluacion Evaluar(string expresion);
        List<IOperador> ObtenerOperadores();
    }
}
