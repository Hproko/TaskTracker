namespace taskTracker;
public class Task
{
    public int Id { get; set; }
    public string Description { get; set; }
    public TaskEstado Status {get; set;}

    public DateTime CreatedAt {get; set;}
    public DateTime UpdateAt {get; set;}
    public Task(int id, string description, TaskEstado status)
    {
        Id = id;

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new Exception("Descricao da task vazia");
        }

        Description = description;
        Status = status;
        CreatedAt = DateTime.Now;
    }

}