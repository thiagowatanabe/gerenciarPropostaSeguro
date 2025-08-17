using System.Net.Http.Json;
using ContratacaoService.Application.Interfaces;

namespace ContratacaoService.Infrastructure.Clients
{
    public class PropostaClient : IPropostaClient
    {
        private readonly HttpClient _http;

        public PropostaClient(HttpClient http) => _http = http;

        public async Task<string?> ObterStatusProposta(Guid propostaId, CancellationToken ct = default)
        {
            var response = await _http.GetAsync($"/api/propostas/{propostaId}", ct);
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadFromJsonAsync<PropostaDto>(cancellationToken: ct);
            return json?.Status;
        }

        private record PropostaDto(Guid Id, string Status);
    }
}