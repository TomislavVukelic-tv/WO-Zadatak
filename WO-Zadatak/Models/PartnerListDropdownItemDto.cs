using WO_Zadatak.Enums;

namespace WO_Zadatak.Models
{
	public class PartnerListDropdownItemDto
    {
		public int PartnerId { get; set; }
		public string FullName { get; set; } = string.Empty;
		public string PartnerNumber { get; set; } = string.Empty;
		public int PartnerTypeId { get; set; }

		public PartnerType PartnerType => (PartnerType)PartnerTypeId;
		public string PartnerTypeName => PartnerType.ToString();
	}
}
