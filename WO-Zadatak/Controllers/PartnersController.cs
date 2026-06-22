using Microsoft.AspNetCore.Mvc;
using WO_Zadatak.Data;
using WO_Zadatak.Models;

namespace WO_Zadatak.Controllers
{
    [ApiController]
    [Route("api/partners")]
    [Produces("application/json")]
    public sealed class PartnersController : ControllerBase
    {
        private readonly IPartnerRepository _partners;

        public PartnersController(IPartnerRepository partners)
        {
            _partners = partners;
        }

        [HttpGet("options")]
        [ProducesResponseType(typeof(IEnumerable<SelectOptionDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<SelectOptionDto>>> GetOptions(CancellationToken cancellationToken)
        {
            var partners = await _partners.GetAllAsync(cancellationToken);

            var options = partners.Select(p => new SelectOptionDto
            {
                Id = p.PartnerId,
                Text = $"[{p.PartnerTypeName}] {p.FullName} (Broj police: {p.PartnerNumber})",
                ParentId = null
            });

            return Ok(options);
        }
    }
}
