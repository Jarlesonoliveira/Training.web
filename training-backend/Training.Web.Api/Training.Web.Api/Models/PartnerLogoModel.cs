namespace Training.Web.Api.Models
{
    /// <summary>
    /// Representa o logo de um parceiro.
    /// </summary>
    public class PartnerLogoModel
    {
        /// <summary>
        /// Identificador único do logo.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nome do parceiro.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// URL da imagem do logo.
        /// </summary>
        public string LogoUrl { get; set; }

        /// <summary>
        /// Status do parceiro (true = ativo, false = inativo).
        /// </summary>
        public bool Status { get; set; }

        /// <summary>
        /// Descrição do parceiro ou do logo.
        /// </summary>
        public string Description { get; set; }
    }
}
