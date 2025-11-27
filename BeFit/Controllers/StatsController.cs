using BeFit.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Controllers
{
    public class StatsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StatsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Stats
        public async Task<IActionResult> Index()
        {
            var fourWeeksAgo = DateTime.Now.AddDays(-28);

            var stats = await _context.TrainingExercises
                .Where(te => te.TrainingSession.StartTime >= fourWeeksAgo)
                .GroupBy(te => te.ExerciseType)
                .Select(g => new
                {
                    ExerciseName = g.Key.Name,
                    Count = g.Count(),
                    TotalReps = g.Sum(te => te.Sets * te.Repetitions),
                    AvgLoad = g.Average(te => te.Load),
                    MaxLoad = g.Max(te => te.Load)
                })
                .ToListAsync();

            return View(stats);
        }
    }
}
