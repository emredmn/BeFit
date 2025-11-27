using System;
using System.ComponentModel.DataAnnotations;

namespace BeFit.Models.DTOs
{
    public class TrainingSessionDTO
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Start Time")]
        public DateTime StartTime { get; set; }

        [Required]
        [Display(Name = "End Time")]
        public DateTime EndTime { get; set; }

        public string? UserId { get; set; }
    }
}
