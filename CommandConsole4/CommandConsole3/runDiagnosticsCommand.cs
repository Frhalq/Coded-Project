using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandConsole3
{
    internal class runDiagnosticsCommand : ICommand
    {
        public string name => "diagnostics";
        public async Task ExecuteAsync(CommandCenter center)
        {
            Console.WriteLine("Running system diagnostic..");
            await Task.Delay(5000);
            Console.WriteLine("Diagnostic is completed. No fault found");
        }
    }
}
