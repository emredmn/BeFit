namespace BeFit.Models
{
    public class ExerciseStats
    {
        public string ExerciseName { get; set; } = string.Empty;
        public int TimesPerformed { get; set; }
        public int TotalReps { get; set; }
        public double AvgLoad { get; set; }
        public double MaxLoad { get; set; }
    }
}
