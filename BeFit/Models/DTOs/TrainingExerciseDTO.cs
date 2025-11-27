using System.ComponentModel.DataAnnotations;

namespace BeFit.Models.DTOs
{
    public class TrainingExerciseDTO
    {
        public int Id { get; set; }

        [Display(Name = "Exercise Type")]
        public int ExerciseTypeId { get; set; }

        [Display(Name = "Exercise Type Name")]
        public string? ExerciseTypeName { get; set; }

        [Display(Name = "Training Session")]
        public int TrainingSessionId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please enter a valid weight")]
        [Display(Name = "Weight (kg)")]
        public int Load { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please enter a valid set")]
        [Display(Name = "Sets")]
        public int Sets { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please enter a valid repetition")]
        [Display(Name = "Repetitions")]
        public int Repetitions { get; set; }
    }
}
