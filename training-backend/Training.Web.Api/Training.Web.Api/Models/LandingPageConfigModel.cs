namespace Training.Web.Api.Models
{
    public class LandingPageConfigModel
    {
        /// <summary>
        /// Título principal da landing page.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Descrição ou texto introdutório.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// URL da imagem de fundo.
        /// </summary>
        public string BackgroundImageUrl { get; set; }

        /// <summary>
        /// Cor primária utilizada no layout.
        /// </summary>
        public string PrimaryColor { get; set; }

        /// <summary>
        /// Cor secundária utilizada no layout.
        /// </summary>
        public string SecondaryColor { get; set; }

        /// <summary>
        /// Lista de links para redes sociais.
        /// </summary>
        public List<string> SocialLinks { get; set; }
    }
}
