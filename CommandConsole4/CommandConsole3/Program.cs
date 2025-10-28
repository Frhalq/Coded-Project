using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandConsole3
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            CommandCenter cmdCenter = new CommandCenter();
            
            await cmdCenter.RunAsync();
        }
    }
}
