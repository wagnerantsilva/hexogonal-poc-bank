using Proposta.Domain.Enums;

namespace Proposta.Application.Interfaces.UseCases
{
    public interface IAlterarStatusPropostaUseCase
    {
        /// <summary>
        /// Altera o status de uma proposta existente com base no ID informado.
        /// </summary>
        /// <param name="id">Identificador único da proposta.</param>
        /// <param name="novoStatus">Novo status a ser atribuído à proposta.</param>
        /// <returns>Retorna true se a alteração foi bem-sucedida, ou false se a proposta não foi encontrada.</returns>
        Task<bool> ExecuteAsync(Guid id, StatusProposta novoStatus);
    }
}
