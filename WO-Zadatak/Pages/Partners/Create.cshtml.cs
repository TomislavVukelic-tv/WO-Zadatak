using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WO_Zadatak.Data;
using WO_Zadatak.Models;

namespace WO_Zadatak.Pages.Partners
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
        public PartnerInputModel Input { get; set; } = new();

        public string? SaveError { get; private set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var newId = await _partners.CreateAsync(Input.ToDto(), cancellationToken);

                return RedirectToPage("/Index", new { NewPartnerId = newId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to insert partner.");
                SaveError = "Spremanje nije uspjelo. Provjerite jedinstvenost broja partnera i eksternog koda.";
                return Page();
            }
        }
    }
}
