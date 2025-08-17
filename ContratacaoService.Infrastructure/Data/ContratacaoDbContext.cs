using ContratacaoService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContratacaoService.Infrastructure.Data
{
    public class ContratacaoDbContext : DbContext
    {
        public ContratacaoDbContext(DbContextOptions<ContratacaoDbContext> options) : base(options) { }

        public DbSet<ContratacaoEntity> Contratacoes => Set<ContratacaoEntity>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<ContratacaoEntity>(cfg =>
            {
                cfg.ToTable("Contratacao");
                cfg.HasKey(c => c.Id);
                cfg.Property(c => c.PropostaId).IsRequired();
                cfg.Property(c => c.DataContratacao).IsRequired();
            });
        }
    }
}