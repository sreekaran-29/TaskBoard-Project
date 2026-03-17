using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskBoard.Models.Model
{
    [Table("ErrorLogs")]
    public class ErrorLogs
    {
        [Key]
        public int Id { get; set; }
        public string Message { get; set; }
        public string StackTrace { get; set; }
        public string Source { get; set; }
        public string UserId { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    }
}
