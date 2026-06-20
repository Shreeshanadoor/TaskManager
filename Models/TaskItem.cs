namespace TaskManager.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        public string? TaskName { get; set; }

        public string? AssignedTo { get; set; }

        public string? Status { get; set; }

        public DateTime DueDate { get; set; }
    }
}