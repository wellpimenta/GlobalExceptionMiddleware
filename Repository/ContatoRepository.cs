
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GlobalExceptionMiddleware.Data;
using GlobalExceptionMiddleware.Entities;

namespace GlobalExceptionMiddleware.Repository
{
    public class ContatoRepository : IContatoRepository
    {
        private readonly ContatoDbContext _context;

        public ContatoRepository(ContatoDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Contato>> GetAllAsync()
        {
            return await Task.FromResult(_context.Contatos.ToList());
        }

        public async Task<Contato> AddAsync(Contato contato)
        {
            _context.Contatos.Add(contato);
            await _context.SaveChangesAsync();
            return contato;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var contato = _context.Contatos.Find(id);
            if (contato == null) return false;
            _context.Contatos.Remove(contato);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
