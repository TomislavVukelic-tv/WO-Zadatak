using Microsoft.AspNetCore.Mvc;
using WO_Zadatak.Data;
using WO_Zadatak.Models;

namespace WO_Zadatak.Controllers
{
    [ApiController]
    [Route("api/policies")]
    [Produces("application/json")]
    public sealed class PoliciesController : ControllerBase
    {
        private readonly IPartnerRepository _partners;
        private readonly ILogger<PoliciesController> _logger;

        public PoliciesController(IPartnerRepository partners, ILogger<PoliciesController> logger)
        {
            _partners = partners;
            _logger = logger;
        }

        [HttpPost]
        [ProducesResponseType(typeof(PartnerListItemDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PartnerListItemDto>> Create(
            [FromBody] PolicyInputModel input,
            CancellationToken cancellationToken)
        {
            try
            {
                await _partners.CreatePolicyAsync(input.ToDto(), cancellationToken);

                var updated = await _partners.GetListItemByIdAsync(input.PartnerId, cancellationToken);
                if (updated is null)
                {
                    return NotFound();
                }

                return Ok(updated);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to insert policy for partner {PartnerId}.", input.PartnerId);
                return Problem("Spremanje police nije uspjelo. Provjerite konekciju na bazu.");
            }
        }
    }
}
