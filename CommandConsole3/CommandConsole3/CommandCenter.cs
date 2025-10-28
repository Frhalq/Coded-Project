using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CommandConsole3
{
    internal class CommandCenter
    {
        public string UserName { get; private set; }
        public bool IsOperational { get; private set; }
        public int CommandsProcessed { get; private set; }

        private readonly Dictionary<string, ICommand> _commands;
        public CommandCenter()
        {
            UserName = "Guest";
            IsOperational = true;
            CommandsProcessed = 0;

            _commands = new Dictionary<string, ICommand>
            {
                { "help", new helpCommand() },
                { "status", new statusCommand() },
                { "set_name", new setNameCommand() },
                { "exit", new exitCommand() },
            };
        }

        public void run()
        {
            Console.WriteLine("Enter --help-- to show you a list of commands");
            while(IsOperational)
            {
                string command = Console.ReadLine().ToLower();

                if(string.IsNullOrEmpty(command))
                {
                    Console.WriteLine("please try again");
                    continue;
                }
                if(_commands.TryGetValue(command, out ICommand commandValue))
                {
                    commandValue.Execute(this);
                    CommandsProcessed++;
                }
                else
                {

                        Console.WriteLine("invalid command, type 'help' to see available commands' list");
                }
 
            }

        }

        internal void UpdateUserName(string newName)
        {
            UserName = newName;
        }

        internal void Stop()
        {
            IsOperational = false; ;
        }
    }
}
