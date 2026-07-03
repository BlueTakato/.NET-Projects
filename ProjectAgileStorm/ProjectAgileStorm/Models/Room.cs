using System.ComponentModel.DataAnnotations;

namespace ProjectAgileStorm.Models
{
    public class Room
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string? Name { get; set; }
        public string ConnectionCode { get; set; } = Guid.NewGuid().ToString().Substring(0, 8);

        public DateTime CreationDate { get; set; } = DateTime.UtcNow;

        public List<TaskItem> Tasks { get; set; }
    }
}
