
using Microsoft.EntityFrameworkCore;
using GlobalExceptionMiddleware.Entities;

namespace GlobalExceptionMiddleware.Data
{
    public class ContatoDbContext : DbContext
    {
        public ContatoDbContext(DbContextOptions<ContatoDbContext> options) : base(options) { }

        public DbSet<Contato> Contatos { get; set; }
    }
}
