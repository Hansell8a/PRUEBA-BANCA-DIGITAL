using BancaDigital.Application.DTOs.Requests;
using BancaDigital.Application.DTOs.Responses;
using BancaDigital.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BancaDigital.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteService _clienteService;

        public ClientesController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [HttpPost]
        public async Task<IActionResult> CrearCliente(
            [FromBody] CrearClienteRequest request)
        {
            var id = await _clienteService.CrearAsync(request);

            var response = new ApiResponse<CrearClienteResponse>
            {
                Success = true,
                Message = "Cliente creado correctamente.",
                Data = new CrearClienteResponse
                {
                    Id = id
                }
            };

            return StatusCode(StatusCodes.Status201Created, response);
        }
    }
}
