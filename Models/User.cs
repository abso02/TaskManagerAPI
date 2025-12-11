using System.Collections.Generic;

namespace TaskManagerAPI.Models
{
    public class User
    {
        public int Id { get; set; }  // Primary Key
        public string Username { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}
