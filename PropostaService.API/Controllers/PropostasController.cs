using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PropostaService.Application.DTOs;
using PropostaService.Application.UseCases;

namespace PropostaService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropostasController : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<PropostaResponse>> Create(
        [FromServices] CriarProposta useCase,
        [FromBody] CreatePropostaRequest req,
        CancellationToken ct)
        {
            var result = await useCase.ExecuteAsync(req, ct);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PropostaResponse>>> List(
            [FromServices] ListarPropostas useCase,
            CancellationToken ct)
        {
            var result = await useCase.ExecuteAsync(ct);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<PropostaResponse>> GetById(
            [FromServices] ObterProposta useCase,
            Guid id,
            CancellationToken ct)
        {
            var result = await useCase.ExecuteAsync(id, ct);
            return result is null ? NotFound() : Ok(result);
        }

        [HttpPatch("{id:guid}/status")]
        public async Task<ActionResult<PropostaResponse>> UpdateStatus(
            [FromServices] AlterarStatusProposta useCase,
            Guid id,
            [FromBody] UpdateStatusRequest req,
            CancellationToken ct)
        {
            var updated = await useCase.ExecuteAsync(id, req.NovoStatus, ct);
            return Ok(updated);
        }
    }
}