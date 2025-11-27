using BeFit.Models.DTOs;
using BeFit.Models;
using System.Linq;

namespace BeFit.Extensions
{
    public static class MappingExtensions
    {
        // ExerciseType Mappings
        public static ExerciseTypeDTO ToDTO(this ExerciseType entity)
        {
            return new ExerciseTypeDTO
            {
                Id = entity.Id,
                Name = entity.Name
            };
        }

        public static ExerciseType ToEntity(this ExerciseTypeDTO dto)
        {
            return new ExerciseType
            {
                Id = dto.Id,
                Name = dto.Name
            };
        }

        // TrainingSession Mappings
        public static TrainingSessionDTO ToDTO(this TrainingSession entity)
        {
            return new TrainingSessionDTO
            {
                Id = entity.Id,
                StartTime = entity.StartTime,
                EndTime = entity.EndTime,
                UserId = entity.UserId
            };
        }

        public static TrainingSession ToEntity(this TrainingSessionDTO dto)
        {
            return new TrainingSession
            {
                Id = dto.Id,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                UserId = dto.UserId
            };
        }

        // TrainingExercise Mappings
        public static TrainingExerciseDTO ToDTO(this TrainingExercise entity)
        {
            return new TrainingExerciseDTO
            {
                Id = entity.Id,
                ExerciseTypeId = entity.ExerciseTypeId,
                ExerciseTypeName = entity.ExerciseType?.Name,
                TrainingSessionId = entity.TrainingSessionId,
                Load = entity.Load,
                Sets = entity.Sets,
                Repetitions = entity.Repetitions
            };
        }

        public static TrainingExercise ToEntity(this TrainingExerciseDTO dto)
        {
            return new TrainingExercise
            {
                Id = dto.Id,
                ExerciseTypeId = dto.ExerciseTypeId,
                TrainingSessionId = dto.TrainingSessionId,
                Load = dto.Load,
                Sets = dto.Sets,
                Repetitions = dto.Repetitions
            };
        }
    }
}
