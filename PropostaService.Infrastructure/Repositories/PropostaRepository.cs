using Microsoft.EntityFrameworkCore;
using PropostaService.Domain.Entities;
using PropostaService.Domain.Interfaces.Repositories;
using PropostaService.Infrastructure.Data;

namespace PropostaService.Infrastructure.Repositories;

public class PropostaRepository : IPropostaRepository
{
    private readonly PropostaDbContext _ctx;
    public PropostaRepository(PropostaDbContext ctx) => _ctx = ctx;

    public async Task AddAsync(PropostaEntity proposta, CancellationToken ct = default) =>
        await _ctx.Propostas.AddAsync(proposta, ct);

    public async Task<PropostaEntity?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _ctx.Propostas.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<PropostaEntity>> ListAsync(CancellationToken ct = default) =>
        await _ctx.Propostas.AsNoTracking().OrderByDescending(p => p.DataCriacao).ToListAsync(ct);

    public Task UpdateAsync(PropostaEntity proposta, CancellationToken ct = default)
    {
        _ctx.Propostas.Update(proposta);
        return Task.CompletedTask;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _ctx.SaveChangesAsync(ct);

}
