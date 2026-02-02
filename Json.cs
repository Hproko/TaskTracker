using System.Text.Json;
using System.Text.Json.Serialization;

namespace taskTracker;

public static class Json {
    
    public static void escreveJson(TasksControl tasks, string path){
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        string json = JsonSerializer.Serialize(tasks, options);
        File.WriteAllText(path, json);        
    }

    public static TasksControl leJson(string path)
    {
        string json = File.ReadAllText(path);

        if (string.IsNullOrWhiteSpace(json))
        {
            return new TasksControl();
        }

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };        
        return JsonSerializer.Deserialize<TasksControl>(json, options)
               ?? new TasksControl();        
    }
}