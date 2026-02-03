

using System;

namespace taskTracker;

internal class Program {
    static void Main (string[] args)
    {
        if (args.Length < 1)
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
            
            //
            // Comando add
            // uso add "Descricao da task"
            case "add":

                if (args.Length != 2)
                {
                    System.Console.WriteLine("Para adicionar use o formado: dotnet run add \"descricao da nova task\"");
                    break;
                }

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

            //
            // Comando update
            // uso update <id task> "Descricao da task"
            case "update":
                if(args.Length != 3)
                {
                    System.Console.WriteLine("Para atualizar use o formado: dotnet run update <id da task> \"nova descricao task\"");
                    break;
                }
                try
                {
                    int id = int.Parse(args[1]);
                    string description = args[2];
                    
                    if (taskList.AtualizaTaskDescricao(id, description))
                    {
                        Json.escreveJson(taskList, path);
                        System.Console.WriteLine("Task atualizada com sucesso");
                        return;
                    }
                    else
                    {                        
                        System.Console.WriteLine("Task não encontrada!");
                    }
                }
                catch
                {
                    System.Console.WriteLine("Id da task deve ser um número inteiro!");
                }

                break;
            
            //
            // Comando delete
            // uso delete <id task>           
            case "delete":
                if(args.Length != 2)
                {
                    System.Console.WriteLine("Para deletar use o formado: dotnet run delete <id da task>");
                    break;
                }

                try
                {
                    int id = int.Parse(args[1]);

                    if (taskList.RemoverTask(id))
                    {
                        Json.escreveJson(taskList, path);
                        System.Console.WriteLine("Task removida com sucesso");
                        return;                        
                    }
                    else{
                        System.Console.WriteLine("Task não encontrada!");                    

                    }                   

                }
                catch
                {
                    System.Console.WriteLine("Id da task deve ser um número inteiro!");
                }
                break;

            //
            // Comando mark-in-progress
            // uso mark-in-progress <id task>    
            case "mark-in-progress":
                if(args.Length != 2)
                {
                    System.Console.WriteLine("Para marcar como in-progress use o formado: dotnet run mark-in-progress <id da task>");
                    break;
                }
                try
                {
                    int id = int.Parse(args[1]);
                    
                    if (taskList.AtualizaTaskEstado(id, TaskEstado.InProgress))
                    {
                        Json.escreveJson(taskList, path);
                        System.Console.WriteLine("Task marcada para in-progress com sucesso");
                        return;
                    }
                    else
                    {                        
                        System.Console.WriteLine("Task não encontrada!");
                    }
                }
                catch
                {
                    System.Console.WriteLine("Id da task deve ser um número inteiro!");
                }            
                break;

            //
            // Comando mark-done
            // uso mark-done <id task>   
            case "mark-done":
                if(args.Length != 2)
                {
                    System.Console.WriteLine("Para marcar como done use o formado: dotnet run mark-done <id da task>");
                    break;
                }
                try
                {
                    int id = int.Parse(args[1]);
                    
                    if (taskList.AtualizaTaskEstado(id, TaskEstado.Done))
                    {
                        Json.escreveJson(taskList, path);
                        System.Console.WriteLine("Task marcada para Done com sucesso");
                        return;
                    }
                    else
                    {                        
                        System.Console.WriteLine("Task não encontrada!");
                    }
                }
                catch
                {
                    System.Console.WriteLine("Id da task deve ser um número inteiro!");
                }            
                break;            

            //
            // Comando list
            // uso list 
            //     list done
            //     list todo
            //     list in-progress  
            case "list":
                //
                // Vamos apenas listas todas as tasks
                // 
                if(args.Length == 1)
                {
                    System.Console.WriteLine("ID | Descrition | Status | Created At | Updated At");

                    foreach(Task t in taskList.Tasks)
                    {
                        System.Console.WriteLine($" {t.Id} | {t.Description} | {t.Status.ToString()} | {t.CreatedAt} | {t.UpdateAt}");
                    }
                }

                if(args.Length == 2)
                {
                    switch (args[1])
                    {

                        case "done":
                            System.Console.WriteLine("ID | Descrition | Status | Created At | Updated At");

                            foreach(Task t in taskList.Tasks)
                            {
                                if(t.Status == TaskEstado.Done)
                                {
                                    System.Console.WriteLine($" {t.Id} | {t.Description} | {t.Status.ToString()} | {t.CreatedAt} | {t.UpdateAt}");
                                    
                                }
                            }                            
                            break;

                        case "todo":
                            System.Console.WriteLine("ID | Descrition | Status | Created At | Updated At");
                            foreach(Task t in taskList.Tasks)
                            {
                                if(t.Status == TaskEstado.Todo)
                                {
                                    System.Console.WriteLine($" {t.Id} | {t.Description} | {t.Status.ToString()} | {t.CreatedAt} | {t.UpdateAt}");
                                    
                                }
                            }                               
                            break;

                        case "in-progress":
                            System.Console.WriteLine("ID | Descrition | Status | Created At | Updated At");
                            foreach(Task t in taskList.Tasks)
                            {
                                if(t.Status == TaskEstado.InProgress)
                                {
                                    System.Console.WriteLine($" {t.Id} | {t.Description} | {t.Status.ToString()} | {t.CreatedAt} | {t.UpdateAt}");
                                    
                                }
                            }                             
                            break;
                        
                        default:
                            System.Console.WriteLine("Comando de listagem inválido!");
                            break;
                    }
                }
                break;
            
            default:
                Console.WriteLine("Comando inválido!");
                return;
        }
    }
}
