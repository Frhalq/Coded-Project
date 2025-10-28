using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandConsole3
{
    internal class statusCommand : ICommand
    {
        public string name => "status";

        public Task ExecuteAsync(CommandCenter center)
        {
            Console.WriteLine("\n--- App Status ---");
            Console.WriteLine($"User Name: {center.UserName}");
            Console.WriteLine($"App Running: {center.IsOperational}");
            Console.WriteLine($"Commands Processed: {center.CommandsProcessed}");

            return Task.CompletedTask;
        }
    }
    
}