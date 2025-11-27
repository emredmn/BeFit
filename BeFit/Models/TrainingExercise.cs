using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeFit.Models
{
    public class TrainingExercise
    {
        public int Id { get; set; }

        [ForeignKey("ExerciseType")]
        [Display(Name = "Exercise Type")]
        public int ExerciseTypeId { get; set; }
        public ExerciseType? ExerciseType { get; set; }

        [ForeignKey("TrainingSession")]
        [Display(Name = "Training Session")]
        public int TrainingSessionId { get; set; }
        public TrainingSession? TrainingSession { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please enter a valid number")]
        [Display(Name = "Weight (kg)")]
        public int Load { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please enter a valid number")]
        [Display(Name = "Sets")]
        public int Sets { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please enter a valid number")]
        [Display(Name = "Repetitions")]
        public int Repetitions { get; set; }
    }
}
