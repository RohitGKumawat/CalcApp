using Microsoft.AspNetCore.Mvc;
using CarpentryCalcApp.Data;
using CarpentryCalcApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CarpentryCalcApp.Controllers
{
    public class CalculationController : Controller
    {
        private readonly CarpentryContext _context;

        public CalculationController(CarpentryContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var projects = _context.Projects.ToList();
            return View(projects);
        }

        [HttpGet]
        public IActionResult Calculate(int projectId)
        {
            var project = _context.Projects.Find(projectId);
            if (project == null)
            {
                return NotFound();
            }
            ViewBag.Project = project;
            return View();
        }

        [HttpPost]
        public IActionResult Calculate(int projectId, double length, double width, double height)
        {
            if (length <= 0 || width <= 0 || height <= 0)
            {
                ViewBag.ErrorMessage = "Dimensions must be positive.";
                ViewBag.Project = _context.Projects.Find(projectId);
                return View();
            }

            var project = _context.Projects.Find(projectId);
            if (project == null)
            {
                return NotFound();
            }

            var materials = _context.Materials.Where(m => m.ProjectId == projectId).ToList();
            var instructions = _context.Instructions.Where(i => i.ProjectId == projectId).OrderBy(i => i.StepNumber).ToList();

            // Calculate board feet for wood (length, width, height in inches)
            double boardFeet = (length * width * height) / 144.0;

            var result = new CalculationResultViewModel
            {
                Project = project,
                Materials = materials.Select(m => new MaterialViewModel
                {
                    Name = m.Name,
                    Unit =  m.Unit,
                    Quantity = m.Unit == "Board Feet" ? m.QuantityPerUnit * boardFeet : m.QuantityPerUnit
                }).ToList(),    
                Instructions = instructions
            };

            return View("Result", result);
        }
    }
}