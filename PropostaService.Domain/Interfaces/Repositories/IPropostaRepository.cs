using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PropostaService.Domain.Entities;

namespace PropostaService.Domain.Interfaces.Repositories
{
    public interface IPropostaRepository
    {
        Task AddAsync(PropostaEntity proposta, CancellationToken ct = default);
        Task<PropostaEntity?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<IReadOnlyList<PropostaEntity>> ListAsync(CancellationToken ct = default);
        Task UpdateAsync(PropostaEntity proposta, CancellationToken ct = default);
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}