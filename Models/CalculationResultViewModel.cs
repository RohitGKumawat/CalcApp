using System.Collections.Generic;

namespace CarpentryCalcApp.Models
{
    public class CalculationResultViewModel
    {
        public Project Project { get; set; } = new Project();
        public List<MaterialViewModel> Materials { get; set; } = new List<MaterialViewModel>();
        public List<Instruction> Instructions { get; set; } = new List<Instruction>();
    }

    public class MaterialViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public double Quantity { get; set; }
    }
}