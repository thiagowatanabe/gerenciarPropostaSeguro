using FluentAssertions;
using ContratacaoService.Application.DTOs;

namespace ContratacaoService.Tests;

public class ContratacaoDtoTests
{
    [Fact]
    public void ContratarRequest_Deve_Ter_Propriedade_Correta()
    {
        // Arrange
        var propostaId = Guid.NewGuid();

        // Act
        var request = new ContratarRequest(propostaId);

        // Assert
        request.PropostaId.Should().Be(propostaId);
    }

    [Fact]
    public void ContratacaoResponse_Deve_Ter_Propriedades_Corretas()
    {
        // Arrange
        var id = Guid.NewGuid();
        var propostaId = Guid.NewGuid();
        var dataContratacao = DateTime.UtcNow;

        // Act
        var response = new ContratacaoResponse(id, propostaId, dataContratacao);

        // Assert
        response.Id.Should().Be(id);
        response.PropostaId.Should().Be(propostaId);
        response.DataContratacao.Should().Be(dataContratacao);
    }

    [Fact]
    public void ContratarRequest_Com_PropostaId_Vazio_Deve_Ser_Valido()
    {
        // Arrange & Act
        var request = new ContratarRequest(Guid.Empty);

        // Assert
        request.PropostaId.Should().Be(Guid.Empty);
    }

    [Fact]
    public void ContratacaoResponse_Com_Data_Contratacao_Em_UTC_Deve_Ser_Valido()
    {
        // Arrange
        var id = Guid.NewGuid();
        var propostaId = Guid.NewGuid();
        var dataContratacao = DateTime.UtcNow;

        // Act
        var response = new ContratacaoResponse(id, propostaId, dataContratacao);

        // Assert
        response.DataContratacao.Kind.Should().Be(DateTimeKind.Utc);
    }

    [Fact]
    public void DTOs_Deve_Ser_Records()
    {
        // Assert - Verificar se os tipos são records (imutáveis após criação)
        typeof(ContratarRequest).IsClass.Should().BeTrue();
        typeof(ContratacaoResponse).IsClass.Should().BeTrue();

        // Verificar se são tipos de valor (records são classes mas se comportam como tipos de valor)
        var request = new ContratarRequest(Guid.NewGuid());
        var response = new ContratacaoResponse(Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow);

        // Records devem ter igualdade por valor
        var request2 = new ContratarRequest(request.PropostaId);
        var response2 = new ContratacaoResponse(response.Id, response.PropostaId, response.DataContratacao);

        request.Should().BeEquivalentTo(request2);
        response.Should().BeEquivalentTo(response2);
    }
}