using System;
using System.Collections.Generic;
using System.Text;

namespace BancaDigital.Application.DTOs.Responses
{
    public class CuentaResponse
    {
        public string NumeroCuenta { get; set; } = string.Empty;

        public decimal Saldo { get; set; }

        public DateTime FechaCreacion { get; set; }

        public string NombreCliente { get; set; } = string.Empty;
    }
}
