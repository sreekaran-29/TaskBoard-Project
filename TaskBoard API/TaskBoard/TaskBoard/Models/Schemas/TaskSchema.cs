using System.ComponentModel.DataAnnotations;

namespace TaskBoard.Models.Schemas
{
    public class TaskSchema
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [MaxLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        public string Title { get; set; }
        public string? Description { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "A valid StatusId is required.")]
        public int StatusId { get; set; }

        [Required(ErrorMessage = "UserId is required.")]
        public string UserId { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Original hours cannot be negative.")]
        public int OriginalHours { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Remaining hours cannot be negative.")]
        public int RemainingHours { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Completed hours cannot be negative.")]
        public int CompletedHours { get; set; }
    }
}
