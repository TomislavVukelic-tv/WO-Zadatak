using System.ComponentModel.DataAnnotations;

namespace WO_Zadatak.Models
{
    public class PolicyInputModel
    {
        [Required(ErrorMessage = "Partner je obavezan.")]
        [Display(Name = "Partner")]
        public int PartnerId { get; set; }

        [Required(ErrorMessage = "Broj police je obavezan.")]
        [StringLength(15, MinimumLength = 10, ErrorMessage = "Broj police mora imati između 10 i 15 znakova.")]
        [Display(Name = "Broj police")]
        public string PolicyNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Iznos police je obavezan.")]
        [Range(0.01, 9999999999999999.99, ErrorMessage = "Iznos police mora biti veći od 0.")]
        [Display(Name = "Iznos police")]
        public decimal Amount { get; set; }

        public PolicyDto ToDto() => new()
        {
            PartnerId = PartnerId,
            PolicyNumber = PolicyNumber.Trim(),
            Amount = Amount
        };
    }
}
