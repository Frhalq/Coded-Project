using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandConsole3
{
    internal class helpCommand : ICommand
    {
        public string name => "help"; 
        public Task ExecuteAsync (CommandCenter center) 
        {
            Console.WriteLine("Available commands:");
            Console.WriteLine("  help      - Show this help list");
            Console.WriteLine("  set_name  - Change your user name");
            Console.WriteLine("  status    - Show current status");
            Console.WriteLine("  history    - List of command history");
            Console.WriteLine("  search_history    - List history of a specific command");
            Console.WriteLine("  diagnostics    - Run system diagnostics");
            Console.WriteLine("  exit      - Exit the command console");

            return Task.CompletedTask;

        }
    }
}
