using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Training.Web.Api.Models;
using Training.Web.Api.Services;

namespace Training.Web.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LeadsController : ControllerBase
    {
        private readonly ILeadService _leadService;

        public LeadsController(ILeadService leadService)
        {
            _leadService = leadService;
        }

        /// <summary>
        /// Cadastra um novo lead.
        /// </summary>
        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(LeadModel), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult CreateLead([FromBody] LeadModel leadModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdLead = _leadService.AddLead(leadModel);
            return CreatedAtAction(nameof(CreateLead), new { id = createdLead.Id }, createdLead);
        }
    }
}
