namespace WO_Zadatak.Models
{
    public class PartnerListQuery
    {
        public string? Name { get; set; }
        public string? PartnerNumber { get; set; }
        public string? CroatianPIN { get; set; }
        public int? PartnerTypeId { get; set; }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 25;
    }
}
