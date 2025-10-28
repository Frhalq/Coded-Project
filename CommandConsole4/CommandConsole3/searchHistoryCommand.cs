using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandConsole3
{
    internal class searchHistoryCommand : ICommand
    {
        public string name => "search_history";
        public Task ExecuteAsync(CommandCenter center)
        {
            Console.WriteLine("Please provide a search command");

            string searchCommand = Console.ReadLine().ToLower();

            var result = center.GetHistory().Where(c => c.ToLower().Contains(searchCommand)).ToList();
            int count = 0;
            Console.WriteLine("Command History:");
            foreach (var item in result)
            {
                count++;
                Console.WriteLine(count + "-" + item);
            }
            
            return Task.CompletedTask;
        }
    }
}
