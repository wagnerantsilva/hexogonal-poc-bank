using Proposta.Application.Interfaces.UseCases;
using Proposta.Domain.Interfaces.Repositories;

namespace Proposta.Application.UseCases
{
    public class ListarPropostasUseCase : IListarPropostasUseCase
    {
        private readonly IPropostaRepository _propostaRepository;

        public ListarPropostasUseCase(IPropostaRepository propostaRepository)
        {
            _propostaRepository = propostaRepository;
        }

        public async Task<IEnumerable<Domain.Entities.Proposta>> ExecuteAsync()
        {
            return await _propostaRepository.ListarTodasAsync();
        }
    }
}