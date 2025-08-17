using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PropostaService.Domain.Entities;

namespace PropostaService.Infrastructure.Data
{
    public class PropostaDbContext : DbContext
    {
        public PropostaDbContext(DbContextOptions<PropostaDbContext> options) : base(options) { }

        public DbSet<PropostaEntity> Propostas => Set<PropostaEntity>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<PropostaEntity>(cfg =>
            {
                cfg.ToTable("Proposta");
                cfg.HasKey(p => p.Id);
                cfg.Property(p => p.ClienteNome).IsRequired().HasMaxLength(100);
                cfg.Property(p => p.ClienteCpf).IsRequired().HasMaxLength(14);
                cfg.Property(p => p.TipoSeguro).IsRequired().HasMaxLength(50);
                cfg.Property(p => p.Valor).HasColumnType("numeric(10,2)");
                cfg.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
                cfg.Property(p => p.DataCriacao).IsRequired();
            });
        }
    }
}