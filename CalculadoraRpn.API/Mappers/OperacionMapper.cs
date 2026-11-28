using CalculadoraRpn.API.Entities;
using CalculadoraRpn.API.Dtos;
using CalculadoraRpn.API.Services;

namespace CalculadoraRpn.API.Mappers
{
    public class OperacionMapper
    {
        public static OperacionEntity AEntidad(string expresion, Evaluacion evaluacion)
        {
            return new OperacionEntity
            {
                Expresion = expresion,
                Resultado = evaluacion.Resultado,
                EsValida = evaluacion.EsValida,
                Error = evaluacion.Error,
                Pasos = evaluacion.Pasos.Select(p => new PasoEntity
                {
                    Orden = p.Orden, Token = p.Token, Pila = p.Pila
                }).ToList()
            };
        }

        public static OperacionDto AResumen(OperacionEntity entidad)
        {
            return new OperacionDto
            {
                Id = entidad.Id, FechaCreacion = entidad.FechaCreacion,
                Expresion = entidad.Expresion, Resultado = entidad.Resultado,
                EsValida = entidad.EsValida, Error = entidad.Error
            };
        }

        public static OperacionDetalleDto ADetalle(OperacionEntity entidad)
        {
            return new OperacionDetalleDto
            {
                Id = entidad.Id, FechaCreacion = entidad.FechaCreacion,
                Expresion = entidad.Expresion, Resultado = entidad.Resultado,
                EsValida = entidad.EsValida, Error = entidad.Error,
                Pasos = entidad.Pasos.OrderBy(p => p.Orden).Select(p => new PasoDto
                {
                    Orden = p.Orden, Token = p.Token, Pila = p.Pila
                }).ToList()
            };
        }
    }
}
