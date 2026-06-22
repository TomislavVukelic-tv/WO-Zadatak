using System.ComponentModel.DataAnnotations;

namespace WO_Zadatak.Models
{
    public class PartnerInputModel
    {
        [Required(ErrorMessage = "Ime je obavezno.")]
        [StringLength(255, MinimumLength = 2, ErrorMessage = "Ime mora imati između 2 i 255 znakova.")]
        [Display(Name = "Ime")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Prezime je obavezno.")]
        [StringLength(255, MinimumLength = 2, ErrorMessage = "Prezime mora imati između 2 i 255 znakova.")]
        [Display(Name = "Prezime")]
        public string LastName { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Adresa može imati najviše 500 znakova.")]
        [Display(Name = "Adresa")]
        public string? Address { get; set; }

        [Required(ErrorMessage = "Broj partnera je obavezan.")]
        [RegularExpression(@"^\d{20}$", ErrorMessage = "Broj partnera mora imati točno 20 znamenki.")]
        [Display(Name = "Broj partnera")]
        public string PartnerNumber { get; set; } = string.Empty;

        [RegularExpression(@"^\d{11}$", ErrorMessage = "OIB mora imati točno 11 znamenki.")]
        [Display(Name = "OIB")]
        public string? CroatianPIN { get; set; }

        [Required(ErrorMessage = "Tip partnera je obavezan.")]
        [Range(1, 2, ErrorMessage = "Tip partnera mora biti Personal ili Legal.")]
        [Display(Name = "Tip partnera")]
        public int PartnerTypeId { get; set; }

        [Required(ErrorMessage = "Email korisnika je obavezan.")]
        [EmailAddress(ErrorMessage = "Neispravna email adresa.")]
        [StringLength(255, ErrorMessage = "Email može imati najviše 255 znakova.")]
        [Display(Name = "Unio korisnik (email)")]
        public string CreatedByUser { get; set; } = string.Empty;

        [Display(Name = "Strani partner")]
        public bool IsForeign { get; set; }

        [Required(ErrorMessage = "Eksterni kod je obavezan.")]
        [StringLength(20, MinimumLength = 10, ErrorMessage = "Eksterni kod mora imati između 10 i 20 znakova.")]
        [Display(Name = "Eksterni kod")]
        public string ExternalCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Spol je obavezan.")]
        [RegularExpression("^[MFN]$", ErrorMessage = "Spol mora biti M, F ili N.")]
        [Display(Name = "Spol")]
        public string Gender { get; set; } = string.Empty;

        public PartnerDto ToDto() => new()
        {
            FirstName = FirstName.Trim(),
            LastName = LastName.Trim(),
            Address = string.IsNullOrWhiteSpace(Address) ? null : Address.Trim(),
            PartnerNumber = PartnerNumber.Trim(),
            CroatianPIN = string.IsNullOrWhiteSpace(CroatianPIN) ? null : CroatianPIN.Trim(),
            PartnerTypeId = PartnerTypeId,
            CreatedByUser = CreatedByUser.Trim(),
            IsForeign = IsForeign,
            ExternalCode = ExternalCode.Trim(),
            Gender = Gender.Trim().ToUpperInvariant()
        };
    }
}
