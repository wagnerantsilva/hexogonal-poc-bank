namespace Proposta.Domain.Enums
{
    public enum StatusProposta
    {

        /// <summary>
        /// Proposta está em análise e ainda não foi aprovada ou rejeitada.
        /// </summary>
        EmAnalise = 0,

        /// <summary>
        /// Proposta foi aprovada.
        /// </summary>
        Aprovada = 1,

        /// <summary>
        /// Proposta foi rejeitada.
        /// </summary>
        Rejeitada = 2,

        /// <summary>
        /// Proposta foi cancelada antes da conclusão.
        /// </summary>
        Cancelada = 3
    }
}