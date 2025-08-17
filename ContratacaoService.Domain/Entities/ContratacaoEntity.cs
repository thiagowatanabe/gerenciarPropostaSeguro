namespace ContratacaoService.Domain.Entities;

public class ContratacaoEntity
{
    private ContratacaoEntity() { }

    public ContratacaoEntity(Guid propostaId)
    {
        if (propostaId == Guid.Empty)
            throw new ArgumentException("Id da proposta é obrigatório");

        Id = Guid.NewGuid();
        PropostaId = propostaId;
        DataContratacao = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid PropostaId { get; private set; }
    public DateTime DataContratacao { get; private set; }
}
