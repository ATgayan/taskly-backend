namespace ContosoPizza.Models;

public class TodoItem
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }

    
    public bool IsCompleted { get; set; }
    public bool IsStarted { get; set; }
    public DateTime DateTime { get; set; }
}


