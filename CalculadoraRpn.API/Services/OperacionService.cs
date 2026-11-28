using CalculadoraRpn.API.Dtos;
using CalculadoraRpn.API.Dtos.Common;
using CalculadoraRpn.API.Database;
using CalculadoraRpn.API.Mappers;
using Microsoft.EntityFrameworkCore;

namespace CalculadoraRpn.API.Services
{
    public class OperacionService : IOperacionService
    {
        private readonly CalculadoraDbContext _context;
        private readonly IRpnService _motor;

        public OperacionService(CalculadoraDbContext context, IRpnService motor)
        {
            _context = context;
            _motor = motor;
        }

        public async Task<ResponseDto<OperacionDetalleDto>> EvaluarAsync(string expresion)
        {
            var evaluacion = _motor.Evaluar(expresion);
            var entidad = OperacionMapper.AEntidad(expresion, evaluacion);
            _context.Operaciones.Add(entidad);
            await _context.SaveChangesAsync();
            return new ResponseDto<OperacionDetalleDto>
            {
                StatusCode = evaluacion.EsValida ? 200 : 400,
                Status = evaluacion.EsValida,
                Message = evaluacion.Error ?? "Operación válida.",
                Data = OperacionMapper.ADetalle(entidad)
            };
        }

        public async Task<ResponseDto<List<OperacionDto>>> ListarAsync()
        {
            var entidades = await _context.Operaciones.OrderByDescending(o => o.FechaCreacion).ToListAsync();
            return new ResponseDto<List<OperacionDto>>
            {
                StatusCode = 200, Status = true, Message = "Historial de operaciones.",
                Data = entidades.Select(OperacionMapper.AResumen).ToList()
            };
        }

        public async Task<ResponseDto<OperacionDetalleDto>> ObtenerAsync(Guid id)
        {
            var entidad = await _context.Operaciones.Include(o => o.Pasos).FirstOrDefaultAsync(o => o.Id == id);
            if (entidad == null) return NoEncontrada<OperacionDetalleDto>();
            return new ResponseDto<OperacionDetalleDto>
            {
                StatusCode = 200, Status = true, Message = "Operación encontrada.",
                Data = OperacionMapper.ADetalle(entidad)
            };
        }

        public async Task<ResponseDto<Guid?>> EliminarAsync(Guid id)
        {
            var entidad = await _context.Operaciones.FindAsync(id);
            if (entidad == null) return NoEncontrada<Guid?>();
            _context.Operaciones.Remove(entidad);
            await _context.SaveChangesAsync();
            return new ResponseDto<Guid?>
            {
                StatusCode = 200, Status = true, Message = "Operación eliminada.", Data = id
            };
        }

        private static ResponseDto<T> NoEncontrada<T>()
        {
            return new ResponseDto<T> { StatusCode = 404, Status = false, Message = "Operación no encontrada." };
        }
    }
}
