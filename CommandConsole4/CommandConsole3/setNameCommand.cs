using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandConsole3
{
    internal class setNameCommand : ICommand
    {
        public string name => "set_name";
        public Task ExecuteAsync(CommandCenter center) 
        {
            Console.Write("Enter your new name: ");
            string newName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(newName))
            {
                Console.WriteLine("Invalid name. Keeping previous name.");
               
            }
            else 
            {
                center.UpdateUserName(newName);
                Console.WriteLine($"Username updated to: {center.UserName}");
            }
            
            return Task.CompletedTask;
        }
       
    }
}

