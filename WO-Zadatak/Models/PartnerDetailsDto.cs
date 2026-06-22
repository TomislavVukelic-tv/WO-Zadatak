using WO_Zadatak.Enums;

namespace WO_Zadatak.Models
{
	public class PartnerDetailsDto
	{
		public int PartnerId { get; set; }
		public string FullName { get; set; } = string.Empty;
		public string? Address { get; set; }
		public string PartnerNumber { get; set; } = string.Empty;
		public string? CroatianPIN { get; set; }
		public int PartnerTypeId { get; set; }
		public DateTime CreatedAtUtc { get; set; }
		public string CreatedByUser { get; set; } = string.Empty;
		public bool IsForeign { get; set; }
		public string ExternalCode { get; set; } = string.Empty;
		public string Gender { get; set; } = string.Empty;
		public int PolicyCount { get; set; }
		public decimal TotalPolicyAmount { get; set; }
		public bool IsFlagged { get; set; }

		public PartnerType PartnerType => (PartnerType)PartnerTypeId;
		public string PartnerTypeName => PartnerType.ToString();
	}
}
