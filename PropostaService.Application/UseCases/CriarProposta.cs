using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PropostaService.Domain.Interfaces.Repositories;
using PropostaService.Domain.Entities;
using PropostaService.Application.DTOs;


namespace PropostaService.Application.UseCases
{
    public class CriarProposta
    {
        private readonly IPropostaRepository _repo;
        public CriarProposta(IPropostaRepository repo) => _repo = repo;

        public async Task<PropostaResponse> ExecuteAsync(CreatePropostaRequest req, CancellationToken ct = default)
        {
            // validações básicas de iniciante
            if (string.IsNullOrWhiteSpace(req.ClienteNome)) throw new ArgumentException("Nome obrigatório");
            if (string.IsNullOrWhiteSpace(req.ClienteCpf) || req.ClienteCpf.Length is < 11 or > 14) throw new ArgumentException("CPF inválido");
            if (string.IsNullOrWhiteSpace(req.TipoSeguro)) throw new ArgumentException("Tipo de seguro obrigatório");
            if (req.Valor <= 0) throw new ArgumentException("Valor deve ser > 0");

            var entity = new PropostaEntity(Guid.NewGuid(), req.ClienteNome, req.ClienteCpf, req.TipoSeguro, req.Valor);
            await _repo.AddAsync(entity, ct);
            await _repo.SaveChangesAsync(ct);
            return PropostaMapper.ToResponse(entity);
        }
    }

    public class ListarPropostas
    {
        private readonly IPropostaRepository _repo;
        public ListarPropostas(IPropostaRepository repo) => _repo = repo;

        public async Task<IReadOnlyList<PropostaResponse>> ExecuteAsync(CancellationToken ct = default)
        {
            var list = await _repo.ListAsync(ct);
            return list.Select(PropostaMapper.ToResponse).ToList();
        }
    }

    public class ObterProposta
    {
        private readonly IPropostaRepository _repo;
        public ObterProposta(IPropostaRepository repo) => _repo = repo;

        public async Task<PropostaResponse?> ExecuteAsync(Guid id, CancellationToken ct = default)
        {
            var p = await _repo.GetByIdAsync(id, ct);
            return p is null ? null : PropostaMapper.ToResponse(p);
        }
    }

    public class AlterarStatusProposta
    {
        private readonly IPropostaRepository _repo;
        public AlterarStatusProposta(IPropostaRepository repo) => _repo = repo;

        public async Task<PropostaResponse> ExecuteAsync(Guid id, string novoStatus, CancellationToken ct = default)
        {
            var p = await _repo.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException("Proposta não encontrada");

            if (!Enum.TryParse<StatusProposta>(novoStatus, ignoreCase: true, out var status))
                throw new ArgumentException("Status inválido. Use: EmAnalise, Aprovada, Rejeitada");

            p.AlterarStatus(status);
            await _repo.UpdateAsync(p, ct);
            await _repo.SaveChangesAsync(ct);
            return PropostaMapper.ToResponse(p);
        }
    }
}