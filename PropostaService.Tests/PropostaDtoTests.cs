using FluentAssertions;
using PropostaService.Application.DTOs;
using PropostaService.Domain.Entities;

namespace PropostaService.Tests;

public class PropostaDtoTests
{
    [Fact]
    public void CreatePropostaRequest_Deve_Ter_Propriedades_Corretas()
    {
        // Arrange
        var nome = "João Silva";
        var cpf = "12345678901";
        var tipoSeguro = "Vida";
        var valor = 1000m;

        // Act
        var request = new CreatePropostaRequest(nome, cpf, tipoSeguro, valor);

        // Assert
        request.ClienteNome.Should().Be(nome);
        request.ClienteCpf.Should().Be(cpf);
        request.TipoSeguro.Should().Be(tipoSeguro);
        request.Valor.Should().Be(valor);
    }

    [Fact]
    public void PropostaResponse_Deve_Ter_Propriedades_Corretas()
    {
        // Arrange
        var id = Guid.NewGuid();
        var nome = "João Silva";
        var cpf = "12345678901";
        var tipoSeguro = "Vida";
        var valor = 1000m;
        var status = "EmAnalise";
        var dataCriacao = DateTime.UtcNow;

        // Act
        var response = new PropostaResponse(id, nome, cpf, tipoSeguro, valor, status, dataCriacao);

        // Assert
        response.Id.Should().Be(id);
        response.ClienteNome.Should().Be(nome);
        response.ClienteCpf.Should().Be(cpf);
        response.TipoSeguro.Should().Be(tipoSeguro);
        response.Valor.Should().Be(valor);
        response.Status.Should().Be(status);
        response.DataCriacao.Should().Be(dataCriacao);
    }

    [Fact]
    public void UpdateStatusRequest_Deve_Ter_Propriedade_Correta()
    {
        // Arrange
        var novoStatus = "Aprovada";

        // Act
        var request = new UpdateStatusRequest(novoStatus);

        // Assert
        request.NovoStatus.Should().Be(novoStatus);
    }

    [Fact]
    public void PropostaMapper_ToResponse_Deve_Mapear_Corretamente()
    {
        // Arrange
        var id = Guid.NewGuid();
        var nome = "João Silva";
        var cpf = "12345678901";
        var tipoSeguro = "Vida";
        var valor = 1000m;
        var dataCriacao = DateTime.UtcNow;

        var proposta = new PropostaEntity(id, nome, cpf, tipoSeguro, valor);

        // Act
        var response = PropostaMapper.ToResponse(proposta);

        // Assert
        response.Should().NotBeNull();
        response.Id.Should().Be(id);
        response.ClienteNome.Should().Be(nome);
        response.ClienteCpf.Should().Be(cpf);
        response.TipoSeguro.Should().Be(tipoSeguro);
        response.Valor.Should().Be(valor);
        response.Status.Should().Be("EmAnalise");
        response.DataCriacao.Should().BeCloseTo(dataCriacao, TimeSpan.FromMilliseconds(100));
    }

    [Fact]
    public void PropostaMapper_ToResponse_Com_Status_Alterado_Deve_Mapear_Corretamente()
    {
        // Arrange
        var proposta = new PropostaEntity(Guid.NewGuid(), "João", "12345678901", "Vida", 1000m);
        proposta.AlterarStatus(StatusProposta.Aprovada);

        // Act
        var response = PropostaMapper.ToResponse(proposta);

        // Assert
        response.Status.Should().Be("Aprovada");
    }

    [Fact]
    public void PropostaMapper_Deve_Ser_Classe_Estatica()
    {
        // Assert
        typeof(PropostaMapper).IsAbstract.Should().BeTrue();
        typeof(PropostaMapper).IsSealed.Should().BeTrue();
    }
}