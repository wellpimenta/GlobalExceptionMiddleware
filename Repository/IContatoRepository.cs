
using System.Collections.Generic;
using System.Threading.Tasks;
using GlobalExceptionMiddleware.Entities;

namespace GlobalExceptionMiddleware.Repository
{
    public interface IContatoRepository
    {
        Task<IEnumerable<Contato>> GetAllAsync();
        Task<Contato> AddAsync(Contato contato);
        Task<bool> DeleteAsync(int id);
    }
}
