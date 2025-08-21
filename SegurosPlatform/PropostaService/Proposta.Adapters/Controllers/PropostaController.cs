using Microsoft.AspNetCore.Mvc;
using Proposta.Application.DTOs;
using Proposta.Application.Interfaces.UseCases;
using Proposta.Domain.Enums;

namespace Proposta.Adapters.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropostaController : ControllerBase
    {
        private readonly ICriarPropostaUseCase _criarPropostaUseCase;
        private readonly IListarPropostasUseCase _listarPropostasUseCase;
        private readonly IAlterarStatusPropostaUseCase _alterarStatusUseCase;

        public PropostaController(
            ICriarPropostaUseCase criarPropostaUseCase,
            IListarPropostasUseCase listarPropostasUseCase,
            IAlterarStatusPropostaUseCase alterarStatusUseCase)
        {
            _criarPropostaUseCase = criarPropostaUseCase;
            _listarPropostasUseCase = listarPropostasUseCase;
            _alterarStatusUseCase = alterarStatusUseCase;
        }

        /// <summary>
        /// Cria uma nova proposta com os dados fornecidos.
        /// </summary>
        /// <param name="dto">Dados da proposta a ser criada.</param>
        /// <returns>Retorna a proposta criada com status 201.</returns>
        [HttpPost]
        public async Task<IActionResult> CriarProposta([FromBody] CriarPropostaDto dto)
        {
            var proposta = await _criarPropostaUseCase.ExecuteAsync(dto);
            return CreatedAtAction(nameof(ObterPropostas), new { id = proposta.Id }, proposta);
        }

        /// <summary>
        /// Retorna a lista de todas as propostas cadastradas.
        /// </summary>
        /// <returns>Lista de propostas com status 200.</returns>
        [HttpGet]
        public async Task<IActionResult> ObterPropostas()
        {
            var propostas = await _listarPropostasUseCase.ExecuteAsync();
            return Ok(propostas);
        }

        /// <summary>
        /// Altera o status de uma proposta existente.
        /// </summary>
        /// <param name="id">ID da proposta a ser atualizada.</param>
        /// <param name="novoStatus">Novo status da proposta.</param>
        /// <returns>Retorna 204 se atualizado com sucesso ou 404 se não encontrado.</returns>
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> AlterarStatus(Guid id, [FromQuery] StatusProposta novoStatus)
        {
            var resultado = await _alterarStatusUseCase.ExecuteAsync(id, novoStatus);
            return resultado ? NoContent() : NotFound();
        }
    }
}
