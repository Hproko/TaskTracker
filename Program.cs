

using System;

namespace taskTracker;

internal class Program {
    static void Main (string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("help");
            return;
        }        
        
        TasksControl taskList = new TasksControl();
        
        string path = "tasks.json";
        
        if (!File.Exists(path))
        {
            Json.escreveJson(taskList, path);
        }

        taskList = Json.leJson(path);

        //
        // Comandos aceitos
        // add
        // update
        // delete
        // mark-in-progress
        // mark-done
        // list
        //
        switch (args[0])
        {
            case "add":
                string taskDescription = args[1];
                try
                {                    
                    Task newTask = new Task(taskList.NextId, taskDescription, TaskEstado.Todo);
                    taskList.NextId++;
                    taskList.Tasks.Add(newTask);
                    Json.escreveJson(taskList, path);
                }
                catch(Exception e)
                {
                    System.Console.WriteLine(e.Message);
                }
                break;

            case "update":
                break;
            
            case "delete":
                break;

            case "mark-in-progress":
                break;

            case "mark-done":
                break;

            case "list":
                break;
            
            default:
                Console.WriteLine("Comando inválido!");
                return;
        }
    }
}
