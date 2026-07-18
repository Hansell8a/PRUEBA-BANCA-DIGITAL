using System;
using System.Collections.Generic;
using System.Text;

namespace BancaDigital.Application.DTOs.Requests
{
    public class RetiroRequest
    {
        public string NumeroCuenta { get; set; } = string.Empty;

        public decimal Monto { get; set; }
    }
}
