using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandConsole3
{
    internal class historyCommand : ICommand
    {
        public string name => "history";

        public Task ExecuteAsync(CommandCenter center)
        {
            var history = center.GetHistory();
            int count = 0;
            Console.WriteLine("Command History:");
            foreach (var item in history)
            {
                count++;
                Console.WriteLine(count + "-" + item);
            }

            return Task.CompletedTask;
        }
    }
}
