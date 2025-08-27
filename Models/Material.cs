namespace CarpentryCalcApp.Models
{
    public class Material
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public double QuantityPerUnit { get; set; }
    }
}