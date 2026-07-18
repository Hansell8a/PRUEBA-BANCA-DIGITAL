using System;
using System.Collections.Generic;
using System.Text;

namespace BancaDigital.Application.DTOs.Responses
{
    public class TransaccionResponse
    {
        public string Tipo { get; set; } = string.Empty;

        public decimal Monto { get; set; }

        public DateTime FechaHora { get; set; }

        public decimal SaldoResultante { get; set; }
    }
}
