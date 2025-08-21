namespace Proposta.Application.Interfaces.UseCases
{
    /// <summary>
    /// Interface que define o contrato para o caso de uso de listagem de propostas.
    /// </summary>
    public interface IListarPropostasUseCase
    {
        /// <summary>
        /// Executa a listagem de todas as propostas cadastradas.
        /// </summary>
        /// <returns>Retorna uma lista de propostas.</returns>
        Task<IEnumerable<Domain.Entities.Proposta>> ExecuteAsync();
    }

}
