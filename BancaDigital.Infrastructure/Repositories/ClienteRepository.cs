using BancaDigital.Domain.Entities;
using BancaDigital.Domain.Interfaces;
using BancaDigital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BancaDigital.Infrastructure.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly ApplicationDbContext _context;

        public ClienteRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AgregarAsync(Cliente cliente)
        {
            await _context.Clientes.AddAsync(cliente);
        }

        public async Task<Cliente?> ObtenerPorIdAsync(Guid id)
        {
            return await _context.Clientes
                .Include(c => c.CuentasBancarias)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> ExisteAsync(Guid id)
        {
            return await _context.Clientes
                .AnyAsync(c => c.Id == id);
        }

        public async Task<IReadOnlyCollection<Cliente>> ObtenerTodosAsync()
        {
            return await _context.Clientes
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task GuardarCambiosAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
