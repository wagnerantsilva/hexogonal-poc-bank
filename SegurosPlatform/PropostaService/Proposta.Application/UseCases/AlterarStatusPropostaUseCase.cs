using Proposta.Application.Interfaces.UseCases;
using Proposta.Domain.Enums;
using Proposta.Domain.Interfaces.Repositories;


namespace Proposta.Application.UseCases
{
    public class AlterarStatusPropostaUseCase : IAlterarStatusPropostaUseCase
    {
        private readonly IPropostaRepository _propostaRepository;

        public AlterarStatusPropostaUseCase(IPropostaRepository propostaRepository)
        {
            _propostaRepository = propostaRepository;
        }

        public async Task<bool> ExecuteAsync(Guid id, StatusProposta novoStatus)
        {
            var proposta = await _propostaRepository.ObterPorIdAsync(id);
            if (proposta == null)
                return false;

            proposta.Status = novoStatus;

            await _propostaRepository.AtualizarAsync(proposta);
            return true;
        }
    }
}