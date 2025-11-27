using System.ComponentModel.DataAnnotations;



namespace BeFit.Models
{
    public class ExerciseType
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Exercise Type")]
        public string Name { get; set; }
    }
}