namespace ProjectAgileStorm.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; } = false;
        public int RoomId { get; set; }
        public Room Room { get; set; } = null!;
        public List<Vote> Votes { get; set; } = new();
    }
}