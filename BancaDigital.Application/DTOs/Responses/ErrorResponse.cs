using System;
using System.Collections.Generic;
using System.Text;

namespace BancaDigital.Application.DTOs.Responses
{
    public class ErrorResponse
    {
        public bool Success => false;

        public int StatusCode { get; set; }

        public string Message { get; set; } = string.Empty;

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
