using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace BeFit.Controllers
{
    [Authorize]
    public class TrainingExercisesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TrainingExercisesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TrainingExercises
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var applicationDbContext = _context.TrainingExercises
                .Include(t => t.ExerciseType)
                .Include(t => t.TrainingSession)
                .Where(t => t.TrainingSession.UserId == userId);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: TrainingExercises/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var trainingExercise = await _context.TrainingExercises
                .Include(t => t.ExerciseType)
                .Include(t => t.TrainingSession)
                .FirstOrDefaultAsync(m => m.Id == id && m.TrainingSession.UserId == userId);

            if (trainingExercise == null)
            {
                return NotFound();
            }

            return View(trainingExercise);
        }

        // GET: TrainingExercises/Create
        public IActionResult Create()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name");
            // Only show user's training sessions
            ViewData["TrainingSessionId"] = new SelectList(_context.TrainingSessions.Where(t => t.UserId == userId).OrderByDescending(t => t.StartTime), "Id", "StartTime");
            return View();
        }

        // POST: TrainingExercises/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ExerciseTypeId,TrainingSessionId,Load,Sets,Repetitions")] TrainingExercise trainingExercise)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var session = await _context.TrainingSessions.FirstOrDefaultAsync(s => s.Id == trainingExercise.TrainingSessionId && s.UserId == userId);
            if (session == null)
            {
                ModelState.AddModelError("TrainingSessionId", "Invalid Training Session.");
            }

            if (ModelState.IsValid && session != null)
            {
                _context.Add(trainingExercise);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", trainingExercise.ExerciseTypeId);
            ViewData["TrainingSessionId"] = new SelectList(_context.TrainingSessions.Where(t => t.UserId == userId).OrderByDescending(t => t.StartTime), "Id", "StartTime", trainingExercise.TrainingSessionId);
            return View(trainingExercise);
        }

        // GET: TrainingExercises/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var trainingExercise = await _context.TrainingExercises
                .Include(t => t.TrainingSession)
                .FirstOrDefaultAsync(t => t.Id == id && t.TrainingSession.UserId == userId);

            if (trainingExercise == null)
            {
                return NotFound();
            }
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", trainingExercise.ExerciseTypeId);
            ViewData["TrainingSessionId"] = new SelectList(_context.TrainingSessions.Where(t => t.UserId == userId).OrderByDescending(t => t.StartTime), "Id", "StartTime", trainingExercise.TrainingSessionId);
            return View(trainingExercise);
        }

        // POST: TrainingExercises/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ExerciseTypeId,TrainingSessionId,Load,Sets,Repetitions")] TrainingExercise trainingExercise)
        {
            if (id != trainingExercise.Id)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var session = await _context.TrainingSessions.FirstOrDefaultAsync(s => s.Id == trainingExercise.TrainingSessionId && s.UserId == userId);
            var existingExercise = await _context.TrainingExercises.Include(t => t.TrainingSession).AsNoTracking().FirstOrDefaultAsync(t => t.Id == id && t.TrainingSession.UserId == userId);

            if (existingExercise == null || session == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(trainingExercise);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TrainingExerciseExists(trainingExercise.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name", trainingExercise.ExerciseTypeId);
            ViewData["TrainingSessionId"] = new SelectList(_context.TrainingSessions.Where(t => t.UserId == userId).OrderByDescending(t => t.StartTime), "Id", "StartTime", trainingExercise.TrainingSessionId);
            return View(trainingExercise);
        }

        // GET: TrainingExercises/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var trainingExercise = await _context.TrainingExercises
                .Include(t => t.ExerciseType)
                .Include(t => t.TrainingSession)
                .FirstOrDefaultAsync(m => m.Id == id && m.TrainingSession.UserId == userId);

            if (trainingExercise == null)
            {
                return NotFound();
            }

            return View(trainingExercise);
        }

        // POST: TrainingExercises/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var trainingExercise = await _context.TrainingExercises
                .Include(t => t.TrainingSession)
                .FirstOrDefaultAsync(t => t.Id == id && t.TrainingSession.UserId == userId);

            if (trainingExercise != null)
            {
                _context.TrainingExercises.Remove(trainingExercise);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool TrainingExerciseExists(int id)
        {
            return _context.TrainingExercises.Any(e => e.Id == id);
        }
    }
}
