using BancaDigital.Domain.Entities;
using BancaDigital.Domain.Interfaces;
using BancaDigital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BancaDigital.Infrastructure.Repositories
{
    public class TransaccionRepository : ITransaccionRepository
    {
        private readonly ApplicationDbContext _context;

        public TransaccionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AgregarAsync(Transaccion transaccion)
        {
            await _context.Transacciones.AddAsync(transaccion);
        }

        public async Task<IReadOnlyCollection<Transaccion>> ObtenerPorCuentaAsync(
            Guid cuentaBancariaId)
        {
            return await _context.Transacciones
                .AsNoTracking()
                .Where(t => t.CuentaBancariaId == cuentaBancariaId)
                .OrderByDescending(t => t.FechaHora)
                .ToListAsync();
        }

        public async Task GuardarCambiosAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
