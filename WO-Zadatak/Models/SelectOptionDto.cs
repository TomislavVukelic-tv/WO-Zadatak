namespace WO_Zadatak.Models
{
    public sealed class SelectOptionDto
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public int? ParentId { get; set; }
    }
}
