using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Training.Web.Api.Models;
using Training.Web.Api.Services;

namespace Training.Web.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LandingController : ControllerBase
    {
        private readonly ILandingPageConfigService _configService;

        public LandingController(ILandingPageConfigService configService)
        {
            _configService = configService;
        }

        /// <summary>
        /// Retorna as configurações da Landing Page.
        /// </summary>
        [HttpGet("config")]
        [ProducesResponseType(typeof(LandingPageConfigModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<LandingPageConfigModel> GetConfig()
        {
            var config = _configService.GetConfig();
            if (config == null)
                return NotFound("Configurações da Landing Page não encontradas.");

            return Ok(config);
        }
    }
}
