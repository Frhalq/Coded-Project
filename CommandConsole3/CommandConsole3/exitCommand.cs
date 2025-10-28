using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandConsole3
{
    internal class exitCommand: ICommand
    {
        public string name => "exit";
        public void Execute(CommandCenter center) 
        {
            center.Stop();
            Console.WriteLine("Goodbye");
        }
    }
}
