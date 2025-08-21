namespace Proposta.Application.DTOs
{
    // <summary>
    /// DTO utilizado para receber os dados necessários para criar uma proposta.
    /// </summary>
    public class CriarPropostaDto
    {
        /// <summary>
        /// Nome do cliente ou solicitante da proposta.
        /// </summary>
        public string? Cliente { get; set; }

        /// <summary>
        /// Valor total da proposta.
        /// </summary>
        public decimal Valor { get; set; }
    }

}
