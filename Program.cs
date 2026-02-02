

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
