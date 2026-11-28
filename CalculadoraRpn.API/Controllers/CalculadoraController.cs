using Microsoft.AspNetCore.Mvc;
using CalculadoraRpn.API.Services;
using CalculadoraRpn.API.Dtos;
using CalculadoraRpn.API.Dtos.Common;
using CalculadoraRpn.API.Mappers;

namespace CalculadoraRpn.API.Controllers
{
    [ApiController]
    [Route("api/calculadora")]
    public class CalculadoraController : ControllerBase
    {
        private readonly IOperacionService _operaciones;
        private readonly IRpnService _motor;

        public CalculadoraController(IOperacionService operaciones, IRpnService motor)
        {
            _operaciones = operaciones;
            _motor = motor;
        }

        [HttpPost("evaluar")]
        public async Task<ActionResult<ResponseDto<OperacionDetalleDto>>> Evaluar([FromBody] EvaluarDto dto)
        {
            var respuesta = await _operaciones.EvaluarAsync(dto.Expresion);
            return StatusCode(respuesta.StatusCode, respuesta);
        }

        [HttpGet("operaciones")]
        public async Task<ActionResult<ResponseDto<List<OperacionDto>>>> Listar()
        {
            var respuesta = await _operaciones.ListarAsync();
            return StatusCode(respuesta.StatusCode, respuesta);
        }

        [HttpGet("operaciones/{id:guid}")]
        public async Task<ActionResult<ResponseDto<OperacionDetalleDto>>> Obtener(Guid id)
        {
            var respuesta = await _operaciones.ObtenerAsync(id);
            return StatusCode(respuesta.StatusCode, respuesta);
        }

        [HttpDelete("operaciones/{id:guid}")]
        public async Task<ActionResult<ResponseDto<Guid?>>> Eliminar(Guid id)
        {
            var respuesta = await _operaciones.EliminarAsync(id);
            return StatusCode(respuesta.StatusCode, respuesta);
        }

        [HttpGet("operadores")]
        public ActionResult<ResponseDto<List<OperadorDto>>> Operadores()
        {
            return Ok(new ResponseDto<List<OperadorDto>>
            {
                StatusCode = 200, Status = true, Message = "Operadores soportados.",
                Data = _motor.ObtenerOperadores().Select(OperadorMapper.ADto).ToList()
            });
        }
    }
}
