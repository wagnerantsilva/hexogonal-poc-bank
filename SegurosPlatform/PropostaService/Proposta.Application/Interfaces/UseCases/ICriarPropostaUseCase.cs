using Proposta.Application.DTOs;

namespace Proposta.Application.Interfaces.UseCases
{
    public interface ICriarPropostaUseCase
    {
        /// <summary>
        /// Executa a criação de uma nova proposta com os dados fornecidos.
        /// </summary>
        /// <param name="dto">Objeto contendo os dados necessários para criar a proposta.</param>
        /// <returns>Retorna a proposta criada.</returns>
        Task<Domain.Entities.Proposta> ExecuteAsync(CriarPropostaDto dto);

    }
}
