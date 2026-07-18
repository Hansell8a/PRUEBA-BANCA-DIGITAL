
namespace BancaDigital.Domain.Exceptions
{
    public class BusinessException : Exception
    {
        public BusinessException(string mensaje) : base(mensaje)
        {
        }
    }
}
