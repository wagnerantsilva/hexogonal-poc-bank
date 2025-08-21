using Microsoft.EntityFrameworkCore;

namespace Proposta.Infrastructure.Persistence.Repositories
{
    public class PropostaRepository : Domain.Interfaces.Repositories.IPropostaRepository
    {
        private readonly PropostaDbContext _context;

        /// <summary>
        /// Construtor que recebe o contexto do banco de dados via injeção de dependência.
        /// </summary>
        /// <param name="context">Contexto do banco de dados.</param>
        public PropostaRepository(PropostaDbContext context)
        {
            _context = context;
        }

        
        public async Task AdicionarAsync(Domain.Entities.Proposta proposta)
        {
            await _context.Propostas.AddAsync(proposta);
            await _context.SaveChangesAsync();
        }

        
        public async Task<IEnumerable<Domain.Entities.Proposta>> ListarTodasAsync()
        {
            return await _context.Propostas.ToListAsync();
        }

        
        public async Task<Domain.Entities.Proposta?> ObterPorIdAsync(Guid id)
        {
            return await _context.Propostas.FindAsync(id);
        }

        
        public async Task AtualizarAsync(Domain.Entities.Proposta proposta)
        {
            _context.Propostas.Update(proposta);
            await _context.SaveChangesAsync();
        }
    }
}
