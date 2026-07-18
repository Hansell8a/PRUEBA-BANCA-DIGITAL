using BancaDigital.Domain.Entities;
using BancaDigital.Domain.Interfaces;
using BancaDigital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BancaDigital.Infrastructure.Repositories
{
    public class CuentaBancariaRepository : ICuentaBancariaRepository
    {
        private readonly ApplicationDbContext _context;

        public CuentaBancariaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AgregarAsync(CuentaBancaria cuentaBancaria)
        {
            await _context.CuentasBancarias.AddAsync(cuentaBancaria);
        }

        public async Task<CuentaBancaria?> ObtenerPorIdAsync(Guid id)
        {
            return await _context.CuentasBancarias
                .Include(c => c.Cliente)
                .Include(c => c.Transacciones)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<CuentaBancaria?> ObtenerPorNumeroAsync(string numeroCuenta)
        {
            return await _context.CuentasBancarias
                .Include(c => c.Cliente)
                .Include(c => c.Transacciones)
                .FirstOrDefaultAsync(c => c.NumeroCuenta == numeroCuenta);
        }

        public async Task<bool> ExisteNumeroCuentaAsync(string numeroCuenta)
        {
            return await _context.CuentasBancarias
                .AnyAsync(c => c.NumeroCuenta == numeroCuenta);
        }

        public async Task GuardarCambiosAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
