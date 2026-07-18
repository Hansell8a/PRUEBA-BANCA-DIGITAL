using BancaDigital.Application.DTOs.Requests;
using BancaDigital.Application.DTOs.Responses;
using BancaDigital.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BancaDigital.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CuentasController : ControllerBase
    {
        private readonly ICuentaBancariaService _cuentaService;
        public CuentasController(ICuentaBancariaService cuentaService)
        {
            _cuentaService = cuentaService;
        }

        [HttpPost]
        public async Task<IActionResult> CrearCuenta(CrearCuentaRequest request)
        {
            var numeroCuenta = await _cuentaService.CrearAsync(request);

            var response = new ApiResponse<CrearCuentaResponse>
            {
                Success = true,
                Message = "Cuenta creada correctamente.",
                Data = new CrearCuentaResponse
                {
                    NumeroCuenta = numeroCuenta
                }
            };

            return StatusCode(StatusCodes.Status201Created, response);
        }

        [HttpGet("{numeroCuenta}")]
        public async Task<IActionResult> ObtenerCuenta(string numeroCuenta)
        {
            var cuenta = await _cuentaService.ObtenerAsync(numeroCuenta);

            var response = new ApiResponse<CuentaResponse>
            {
                Success = true,
                Message = "Consulta realizada correctamente.",
                Data = cuenta
            };

            return Ok(response);
        }
    }
}
