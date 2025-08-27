using Microsoft.EntityFrameworkCore;
using CarpentryCalcApp.Models;

namespace CarpentryCalcApp.Data
{
    public class CarpentryContext : DbContext
    {
        public CarpentryContext(DbContextOptions<CarpentryContext> options) : base(options) { }

        public DbSet<Project> Projects { get; set; }
        public DbSet<Material> Materials { get; set; }
        public DbSet<Instruction> Instructions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Project>().HasData(
                new Project { Id = 1, Name = "Table", Description = "Simple wooden table" },
                new Project { Id = 2, Name = "Wardrobe", Description = "Basic wardrobe with shelves" }
            );

            modelBuilder.Entity<Material>().HasData(
                new Material { Id = 1, ProjectId = 1, Name = "Pine Board", Unit = "Board Feet", QuantityPerUnit = 1.0 },
                new Material { Id = 2, ProjectId = 1, Name = "Screws", Unit = "Count", QuantityPerUnit = 20.0 },
                new Material { Id = 3, ProjectId = 2, Name = "Plywood Sheet", Unit = "Sheet", QuantityPerUnit = 2.0 },
                new Material { Id = 4, ProjectId = 2, Name = "Hinges", Unit = "Count", QuantityPerUnit = 4.0 }
            );

            modelBuilder.Entity<Instruction>().HasData(
                new Instruction { Id = 1, ProjectId = 1, StepNumber = 1, Description = "Cut four legs to 30 inches each." },
                new Instruction { Id = 2, ProjectId = 1, StepNumber = 2, Description = "Cut tabletop to 48x24 inches." },
                new Instruction { Id = 3, ProjectId = 2, StepNumber = 1, Description = "Cut two plywood sheets to 72x24 inches for wardrobe sides." },
                new Instruction { Id = 4, ProjectId = 2, StepNumber = 2, Description = "Attach hinges to door panel." }
            );
        }
    }
}