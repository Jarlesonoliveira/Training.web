using System.ComponentModel.DataAnnotations;

namespace Training.Web.Api.Models
{
    /// <summary>
    /// Representa um lead capturado pela aplicação.
    /// </summary>
    public class LeadModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "O email é obrigatório.")]
        [EmailAddress(ErrorMessage = "O email informado não é válido.")]
        public string Email { get; set; }

        [Phone(ErrorMessage = "O telefone informado não é válido.")]
        public string Phone { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
