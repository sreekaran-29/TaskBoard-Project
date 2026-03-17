using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskBoard.Models.Model;

namespace TaskBoard.Models
{
    public class APPDbContext : IdentityDbContext
    {
        public APPDbContext(DbContextOptions<APPDbContext> options) : base(options)
        {

        }
        public DbSet<Users> users { get; set; }
        public DbSet<Tasks> tasks { get; set; }
        public DbSet<Model.TaskStatus> taskStatuses { get; set; }
        public DbSet<ErrorLogs> errorLogs { get; set; } 
        public DbSet<AuditLogs> auditLogs { get; set; } 
    }
}
