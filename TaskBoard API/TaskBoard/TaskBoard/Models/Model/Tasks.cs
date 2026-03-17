using System.ComponentModel.DataAnnotations.Schema;

namespace TaskBoard.Models.Model
{
    [Table("Tasks")]
    public class Tasks
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public string? Discussion { get; set; }
        public int StatusId { get; set; }
        [ForeignKey("StatusId")]
        public TaskStatus TaskStatus { get; set; }
        public string UserId { get; set; }
        [ForeignKey("UserId")]          
        public Users User { get; set; }
        public int OriginalHours { get; set; }
        public int RemainingHours { get; set; }
        public int? CompletedHours { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
