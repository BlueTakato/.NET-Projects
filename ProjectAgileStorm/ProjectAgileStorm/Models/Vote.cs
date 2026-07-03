namespace ProjectAgileStorm.Models
{
    public class Vote
    {
        public int Id { get; set; }
        public string Value { get; set; } = string.Empty;
        public int TaskItemId { get; set; }
        public TaskItem TaskItem { get; set; } = null!;

        //Vinculación con identity  
        public string UserId { get; set; } = string.Empty;
    }
}