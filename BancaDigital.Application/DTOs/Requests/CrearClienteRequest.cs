
namespace BancaDigital.Application.DTOs.Requests
{
    public class CrearClienteRequest
    {
        public string NombreCompleto { get; set; } = string.Empty;

        public DateTime FechaNacimiento { get; set; }

        public int Genero { get; set; }

        public decimal IngresosMensuales { get; set; }
    }
}
