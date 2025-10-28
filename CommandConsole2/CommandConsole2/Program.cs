using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandConsole2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CommandCenter center = new CommandCenter();
            center.run();
        }
    }
}
