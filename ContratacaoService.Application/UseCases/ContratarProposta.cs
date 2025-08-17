using ContratacaoService.Application.DTOs;
using ContratacaoService.Application.Interfaces;
using ContratacaoService.Domain.Entities;
using ContratacaoService.Domain.Interfaces.Repositories;

namespace ContratacaoService.Application.UseCases
{
    public class ContratarProposta
    {
        private readonly IContratacaoRepository _repo;
        private readonly IPropostaClient _propostaClient;

        public ContratarProposta(IContratacaoRepository repo, IPropostaClient propostaClient)
        {
            _repo = repo;
            _propostaClient = propostaClient;
        }

        public async Task<ContratacaoResponse> ExecuteAsync(ContratarRequest req, CancellationToken ct = default)
        {
            var status = await _propostaClient.ObterStatusProposta(req.PropostaId, ct);

            if (status is null)
                throw new InvalidOperationException("Proposta não encontrada no PropostaService.");

            if (!status.Equals("Aprovada", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"Proposta não pode ser contratada (status atual: {status}).");

            var entity = new ContratacaoEntity(req.PropostaId);
            await _repo.AddAsync(entity, ct);
            await _repo.SaveChangesAsync(ct);

            return new ContratacaoResponse(entity.Id, entity.PropostaId, entity.DataContratacao);
        }
    }
}