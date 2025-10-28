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
        public void Execute (CommandCenter center) 
        {
            Console.WriteLine("Available commands:");
            Console.WriteLine("  help      - Show this help list");
            Console.WriteLine("  set_name  - Change your user name");
            Console.WriteLine("  status    - Show current status");
            Console.WriteLine("  exit      - Exit the command console");

        }
    }
}
