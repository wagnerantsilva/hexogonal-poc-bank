using Proposta.Application.DTOs;
using Proposta.Application.Interfaces.UseCases;
using Proposta.Domain.Interfaces.Repositories;

namespace Proposta.Application.UseCases
{
    public class CriarPropostaUseCase : ICriarPropostaUseCase
    {
        private readonly IPropostaRepository _propostaRepository;

        public CriarPropostaUseCase(IPropostaRepository propostaRepository)
        {
            _propostaRepository = propostaRepository;
        }

        public async Task<Domain.Entities.Proposta> ExecuteAsync(CriarPropostaDto dto)
        {
            var proposta = new Domain.Entities.Proposta
            {
                Cliente = dto.Cliente,
                Valor = dto.Valor
            };

            await _propostaRepository.AdicionarAsync(proposta);
            return proposta;
        }
    }
}
