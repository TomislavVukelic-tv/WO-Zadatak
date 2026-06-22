using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WO_Zadatak.Data;
using WO_Zadatak.Models;

namespace WO_Zadatak.Pages.Policies
{
    public class CreateModel : PageModel
    {
        private readonly IPartnerRepository _partners;
        private readonly ILogger<CreateModel> _logger;

        public CreateModel(IPartnerRepository partners, ILogger<CreateModel> logger)
        {
            _partners = partners;
            _logger = logger;
        }

        [BindProperty]
        public PolicyInputModel Input { get; set; } = new();

        public string? SaveError { get; private set; }
        
        [BindProperty(SupportsGet = true)]
        public int? PartnerId { get; set; }

        public void OnGet()
        {
            if (PartnerId is not null)
            {
                Input.PartnerId = PartnerId.Value;
            }
        }

        public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                await _partners.CreatePolicyAsync(Input.ToDto(), cancellationToken);

                return RedirectToPage("/Index", new { NewPartnerId = Input.PartnerId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to insert policy.");
                SaveError = "Spremanje police nije uspjelo. Provjerite unos i konekciju na bazu.";
                return Page();
            }
        }
    }
}
