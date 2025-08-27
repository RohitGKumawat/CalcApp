namespace CarpentryCalcApp.Models
{
    public class Instruction
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public int StepNumber { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}