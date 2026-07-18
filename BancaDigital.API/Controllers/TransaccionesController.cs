using BancaDigital.Application.DTOs.Requests;
using BancaDigital.Application.DTOs.Responses;
using BancaDigital.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BancaDigital.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransaccionesController : ControllerBase
    {
        private readonly ITransaccionService _transaccionService;

        public TransaccionesController(ITransaccionService transaccionService)
        {
            _transaccionService = transaccionService;
        }

        [HttpPost("deposito")]
        public async Task<IActionResult> Deposito(DepositoRequest request)
        {
            await _transaccionService.DepositarAsync(request);


            var response = new ApiResponse<object>
            {
                Success = true,
                Message = "Depósito realizado correctamente.",
                Data = null
            };

            return Ok(response);
        }

        [HttpPost("retiro")]
        public async Task<IActionResult> Retiro(RetiroRequest request)
        {
            await _transaccionService.RetirarAsync(request);

            var response = new ApiResponse<object>
            {
                Success = true,
                Message = "Retiro realizado correctamente.",
                Data = null
            };

            return Ok(response);
        }

        [HttpGet("{numeroCuenta}/transacciones")]
        public async Task<IActionResult> Historial(string numeroCuenta)
        {
            var historial =
                await _transaccionService.ObtenerHistorialAsync(numeroCuenta);

            var response = new ApiResponse<IReadOnlyCollection<TransaccionResponse>>
            {
                Success = true,
                Message = "Historial obtenido correctamente.",
                Data = historial
            };

            return Ok(response);
        }
    }
}
