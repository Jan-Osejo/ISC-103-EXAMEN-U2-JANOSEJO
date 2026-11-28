using CalculadoraRpn.API.Dtos;
using CalculadoraRpn.API.Dtos.Common;

namespace CalculadoraRpn.API.Services
{
    public interface IOperacionService
    {
        Task<ResponseDto<OperacionDetalleDto>> EvaluarAsync(string expresion);
        Task<ResponseDto<List<OperacionDto>>> ListarAsync();
        Task<ResponseDto<OperacionDetalleDto>> ObtenerAsync(Guid id);
        Task<ResponseDto<Guid?>> EliminarAsync(Guid id);
    }
}
