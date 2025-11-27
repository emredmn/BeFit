using System.ComponentModel.DataAnnotations;

namespace BeFit.Models.DTOs
{
    public class ExerciseTypeDTO
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Exercise Name")]
        public string Name { get; set; } = string.Empty;
    }
}
