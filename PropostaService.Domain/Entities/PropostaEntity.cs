namespace PropostaService.Domain.Entities;

public enum StatusProposta
{
    EmAnalise = 0,
    Aprovada = 1,
    Rejeitada = 2
}
public class PropostaEntity
{
    // regra: entidade nasce em análise
    private PropostaEntity() { }

    public PropostaEntity(Guid id, string clienteNome, string clienteCpf, string tipoSeguro, decimal valor)
    {
        Id = id == Guid.Empty ? Guid.NewGuid() : id;

        var nomeTrimmed = clienteNome?.Trim();
        if (string.IsNullOrEmpty(nomeTrimmed))
            throw new ArgumentNullException(nameof(clienteNome));
        ClienteNome = nomeTrimmed;

        var cpfTrimmed = clienteCpf?.Trim();
        if (string.IsNullOrEmpty(cpfTrimmed))
            throw new ArgumentNullException(nameof(clienteCpf));
        ClienteCpf = cpfTrimmed;

        var tipoTrimmed = tipoSeguro?.Trim();
        if (string.IsNullOrEmpty(tipoTrimmed))
            throw new ArgumentNullException(nameof(tipoSeguro));
        TipoSeguro = tipoTrimmed;

        Valor = valor <= 0 ? throw new ArgumentOutOfRangeException(nameof(valor)) : valor;
        Status = StatusProposta.EmAnalise;
        DataCriacao = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string ClienteNome { get; private set; } = default!;
    public string ClienteCpf { get; private set; } = default!;
    public string TipoSeguro { get; private set; } = default!;
    public decimal Valor { get; private set; }
    public StatusProposta Status { get; private set; }
    public DateTime DataCriacao { get; private set; }

    public void AlterarStatus(StatusProposta novo)
    {
        // regras simples de transição
        if (Status == StatusProposta.Aprovada || Status == StatusProposta.Rejeitada)
            throw new InvalidOperationException("Propostas finalizadas não podem mudar de status.");

        if (novo == StatusProposta.EmAnalise)
            throw new InvalidOperationException("Não é permitido retornar para 'Em Análise'.");

        Status = novo;
    }

}
