using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandConsole3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CommandCenter cmdCenter = new CommandCenter();
            cmdCenter.run();
        }
    }
}
