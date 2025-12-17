using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Training.Web.Api.Models;
using Training.Web.Api.Services;

namespace Training.Web.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class PartnersController : ControllerBase
    {
        private readonly IPartnerService _partnerService;

        public PartnersController(IPartnerService partnerService)
        {
            _partnerService = partnerService;
        }

        /// Retorna a lista de logos dos parceiros, com filtro por status e ordenação configurável.
        /// </summary>
        /// <param name="status">true para ativos, false para inativos, null para todos.</param>
        /// <param name="orderBy">Campo para ordenação (name, status).</param>
        /// <param name="direction">Direção da ordenação (asc, desc).</param>
        [HttpGet("logos")]
        [ProducesResponseType(typeof(List<PartnerLogoModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<List<PartnerLogoModel>> GetLogos([FromQuery] bool? status, [FromQuery] string? orderBy, [FromQuery] string? direction)
        {
            var logos = _partnerService.GetPartnerLogos(status, orderBy, direction);
            return Ok(logos);
        }
    }
}
