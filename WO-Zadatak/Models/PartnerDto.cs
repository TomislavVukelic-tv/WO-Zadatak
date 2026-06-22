using WO_Zadatak.Enums;

namespace WO_Zadatak.Models
{
	public class PartnerDto
	{
		public int PartnerId { get; set; }
		public string FirstName { get; set; } = string.Empty;
		public string LastName { get; set; } = string.Empty;
		public string? Address { get; set; }
		public string PartnerNumber { get; set; } = string.Empty;
		public string? CroatianPIN { get; set; }
		public int PartnerTypeId { get; set; }
		public DateTime CreatedAtUtc { get; set; }
		public string CreatedByUser { get; set; } = string.Empty;
		public bool IsForeign { get; set; }
		public string ExternalCode { get; set; } = string.Empty;
		public string Gender { get; set; } = string.Empty;

		public PartnerType PartnerType => (PartnerType)PartnerTypeId;
		public string FullName => $"{FirstName} {LastName}";
	}
}
