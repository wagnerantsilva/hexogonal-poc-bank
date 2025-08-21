namespace Proposta.Domain.Interfaces.Repositories
{

    /// <summary>
    /// Interface que define o contrato para operações de persistência da entidade Proposta.
    /// </summary>
    public interface IPropostaRepository
    {
        /// <summary>
        /// Adiciona uma nova proposta ao repositório.
        /// </summary>
        /// <param name="proposta">Objeto da proposta a ser adicionada.</param>
        /// <returns>Task representando a operação assíncrona.</returns>
        Task AdicionarAsync(Domain.Entities.Proposta proposta);

        /// <summary>
        /// Retorna todas as propostas cadastradas.
        /// </summary>
        /// <returns>Lista de propostas.</returns>
        Task<IEnumerable<Domain.Entities.Proposta>> ListarTodasAsync();

        /// <summary>
        /// Busca uma proposta pelo seu identificador único.
        /// </summary>
        /// <param name="id">ID da proposta.</param>
        /// <returns>Proposta encontrada ou null.</returns>
        Task<Domain.Entities.Proposta?> ObterPorIdAsync(Guid id);

        /// <summary>
        /// Atualiza os dados de uma proposta existente.
        /// </summary>
        /// <param name="proposta">Objeto da proposta com os dados atualizados.</param>
        /// <returns>Task representando a operação assíncrona.</returns>
        Task AtualizarAsync(Domain.Entities.Proposta proposta);
    }
}
