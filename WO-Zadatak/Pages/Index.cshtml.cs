using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WO_Zadatak.Data;
using WO_Zadatak.Models;

namespace WO_Zadatak.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IPartnerRepository _partners;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(IPartnerRepository partners, ILogger<IndexModel> logger)
        {
            _partners = partners;
            _logger = logger;
        }

        public static readonly int[] PageSizeOptions = { 25, 50, 100, 200 };

        public IReadOnlyList<PartnerListItemDto> Partners { get; private set; } = Array.Empty<PartnerListItemDto>();

        public string? LoadError { get; private set; }

        [BindProperty(SupportsGet = true)]
        public int? NewPartnerId { get; set; }


        [BindProperty(SupportsGet = true)]
        public string? Name { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? PartnerNumber { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Oib { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? Tip { get; set; }


        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;

        [BindProperty(SupportsGet = true)]
        public int PageSize { get; set; } = 25;

        public int TotalCount { get; private set; }
        public int TotalPages { get; private set; }

        public async Task OnGetAsync(CancellationToken cancellationToken)
        {
            if (!PageSizeOptions.Contains(PageSize)) PageSize = 25;
            if (PageNumber < 1) PageNumber = 1;

            try
            {
                var result = await _partners.GetFilteredAndPagedAsync(new PartnerListQuery
                {
                    Name = Name,
                    PartnerNumber = PartnerNumber,
                    CroatianPIN = Oib,
                    PartnerTypeId = Tip,
                    PageNumber = PageNumber,
                    PageSize = PageSize
                }, cancellationToken);

                TotalCount = result.TotalCount;
                TotalPages = result.TotalPages;
                PageNumber = result.PageNumber;
                Partners = result.Items;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load partners.");
                LoadError = "Could not load partners. Check the database connection (ConnectionStrings:DefaultConnection).";
            }
        }

        public IReadOnlyList<int?> GetPageWindow()
        {
            if (TotalPages <= 1)
            {
                return Array.Empty<int?>();
            }

            var pages = new SortedSet<int> { 1, TotalPages };
            for (int p = PageNumber - 2; p <= PageNumber + 2; p++)
            {
                if (p >= 1 && p <= TotalPages)
                {
                    pages.Add(p);
                }
            }

            var window = new List<int?>();
            int previous = 0;
            foreach (var p in pages)
            {
                if (previous != 0 && p - previous > 1)
                {
                    window.Add(null);
                }
                window.Add(p);
                previous = p;
            }

            return window;
        }

        public async Task<IActionResult> OnGetDetailsAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                var details = await _partners.GetByIdAsync(id, cancellationToken);
                if (details is null)
                {
                    return NotFound();
                }

                var policies = await _partners.GetPoliciesByPartnerIdAsync(id, cancellationToken);

                return new JsonResult(new { details, policies });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load partner {PartnerId}.", id);
                return StatusCode(500, "Could not load partner details.");
            }
        }
    }
}
