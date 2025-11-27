using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<BeFit.Models.ExerciseType> ExerciseTypes { get; set; }
        public DbSet<BeFit.Models.TrainingSession> TrainingSessions { get; set; }
        public DbSet<BeFit.Models.TrainingExercise> TrainingExercises { get; set; }
    }
}
