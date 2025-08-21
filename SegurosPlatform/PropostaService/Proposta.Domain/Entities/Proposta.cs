using Proposta.Domain.Enums;

namespace Proposta.Domain.Entities
{
    public class Proposta
    {

        /// <summary>
        /// Identificador único da proposta.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Nome do cliente ou solicitante da proposta.
        /// </summary>
        public string? Cliente { get; set; }

        /// <summary>
        /// Valor total da proposta.
        /// </summary>
        public decimal Valor { get; set; }

        /// <summary>
        /// Data de criação da proposta.
        /// </summary>
        public DateTime DataCriacao { get; set; }

        /// <summary>
        /// Status atual da proposta.
        /// </summary>
        public StatusProposta Status { get; set; }

        /// <summary>
        /// Construtor padrão para inicialização da proposta.
        /// </summary>
        public Proposta()
        {
            Id = Guid.NewGuid();
            DataCriacao = DateTime.UtcNow;
            Status = StatusProposta.EmAnalise;
        }
    }
}