using ContratacaoService.Application.DTOs;
using ContratacaoService.Application.UseCases;
using ContratacaoService.Domain.Interfaces.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ContratacaoService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContratacoesController : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<ContratacaoResponse>> Contratar(
        [FromServices] ContratarProposta useCase,
        [FromBody] ContratarRequest req,
        CancellationToken ct)
        {
            var result = await useCase.ExecuteAsync(req, ct);
            return CreatedAtAction(nameof(List), new { id = result.Id }, result);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ContratacaoResponse>>> List(
            [FromServices] IContratacaoRepository repo,
            CancellationToken ct)
        {
            var list = await repo.ListAsync(ct);
            var resp = list.Select(c => new ContratacaoResponse(c.Id, c.PropostaId, c.DataContratacao));
            return Ok(resp);
        }
    }
}