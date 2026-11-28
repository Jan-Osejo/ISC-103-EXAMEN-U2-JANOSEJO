using CalculadoraRpn.API.Dtos;
using CalculadoraRpn.API.Operators;

namespace CalculadoraRpn.API.Mappers
{
    public class OperadorMapper
    {
        public static OperadorDto ADto(IOperador operador)
        {
            return new OperadorDto { Simbolo = operador.Simbolo, Descripcion = operador.Describir() };
        }
    }
}
