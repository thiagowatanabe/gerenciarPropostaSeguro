using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ContratacaoService.Domain.Entities;
using ContratacaoService.Domain.Interfaces.Repositories;
using ContratacaoService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ContratacaoService.Infrastructure.Repositories
{
    public class ContratacaoRepository : IContratacaoRepository
    {
        private readonly ContratacaoDbContext _ctx;
        public ContratacaoRepository(ContratacaoDbContext ctx) => _ctx = ctx;

        public async Task AddAsync(ContratacaoEntity contratacao, CancellationToken ct = default) =>
            await _ctx.Contratacoes.AddAsync(contratacao, ct);

        public async Task<IReadOnlyList<ContratacaoEntity>> ListAsync(CancellationToken ct = default) =>
            await _ctx.Contratacoes.AsNoTracking().OrderByDescending(c => c.DataContratacao).ToListAsync(ct);

        public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
            _ctx.SaveChangesAsync(ct);
    }
}