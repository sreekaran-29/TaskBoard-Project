namespace TaskBoard.Models.DTO
{
    public class TaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string AssignedTo { get; set; }
        public int OriginalHours { get; set; }
        public int RemainingHours { get; set; }
        public int? CompletedHours { get; set; }
        public string Discussion { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}