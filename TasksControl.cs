namespace taskTracker;
public class TasksControl
{
    public int NextId { get; set; }
    public List<Task> Tasks {get; set;} = new();

    public bool RemoverTask(int id)
    {
        var task = Tasks.FirstOrDefault(t => t.Id == id);

        if (task == null)
        {
            return false;
        }

        Tasks.Remove(task);
        return true;
    }

    public bool AtualizaTaskDescricao(int id, string description)
    {
        var task = Tasks.FirstOrDefault(t => t.Id == id);

        if (task == null)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new Exception("Descricao da task vazia");
        }

        task.Description = description;
        task.UpdateAt = DateTime.Now;
        return true;
    }

    public bool AtualizaTaskEstado(int id, TaskEstado status)
    {
        var task = Tasks.FirstOrDefault(t => t.Id == id);

        if (task == null)
        {
            return false;
        }

        task.Status = status;
        task.UpdateAt = DateTime.Now;
        return true;
    }    
}