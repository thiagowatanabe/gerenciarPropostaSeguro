
namespace ContratacaoService.Application.Interfaces
{
    public interface IPropostaClient
    {
        Task<string?> ObterStatusProposta(Guid propostaId, CancellationToken ct = default);
    }
}