using PropostaService.Domain.Entities;

namespace PropostaService.Application.DTOs;

public record CreatePropostaRequest(string ClienteNome, string ClienteCpf, string TipoSeguro, decimal Valor);
public record PropostaResponse(Guid Id, string ClienteNome, string ClienteCpf, string TipoSeguro, decimal Valor, string Status, DateTime DataCriacao);
public record UpdateStatusRequest(string NovoStatus);

public static class PropostaMapper
{
    public static PropostaResponse ToResponse(PropostaEntity p) =>
        new(p.Id, p.ClienteNome, p.ClienteCpf, p.TipoSeguro, p.Valor, p.Status.ToString(), p.DataCriacao);
}
