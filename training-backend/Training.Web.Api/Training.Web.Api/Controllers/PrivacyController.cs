using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Training.Web.Api.Models;

namespace Training.Web.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PrivacyController : ControllerBase
    {
        [HttpGet("policy")]
        public ActionResult<PrivacyPolicyModel> GetPolicy()
        {
            var policy = new PrivacyPolicyModel
            {
                Version = "1.0",
                Content = "Texto da política de privacidade conforme LGPD...",
                LastUpdated = DateTime.UtcNow
            };
            return Ok(policy);
        }

        [HttpPost("consent")]
        public IActionResult RegisterConsent([FromBody] string userId)
        {
            // Salvar consentimento no banco
            return Ok(new { message = "Consentimento registrado com sucesso." });
        }

        [HttpPost("delete")]
        public IActionResult DeleteData([FromBody] string userId)
        {
            // Processar exclusão/anonimização
            return Ok(new { message = "Solicitação de exclusão processada." });
        }
    }
}
