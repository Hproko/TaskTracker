namespace taskTracker;
public class TasksControl
{
    public int NextId { get; set; }
    public List<Task> Tasks {get; set;} = new();
}