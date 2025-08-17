
using ContratacaoService.Domain.Entities;

namespace ContratacaoService.Domain.Interfaces.Repositories
{
    public interface IContratacaoRepository
    {
        Task AddAsync(ContratacaoEntity contratacao, CancellationToken ct = default);
        Task<IReadOnlyList<ContratacaoEntity>> ListAsync(CancellationToken ct = default);
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}