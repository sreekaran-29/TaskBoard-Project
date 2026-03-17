using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskBoard.Models.Model
{
    [Table("TaskStatus")]
    public class TaskStatus
    {
        [Key]
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    }
}
