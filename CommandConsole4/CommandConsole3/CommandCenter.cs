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
        private readonly List<String> _commandHistory = new List<String>();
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
                { "history", new historyCommand() },
                { "search_history", new searchHistoryCommand() },
                { "diagnostics", new runDiagnosticsCommand() }
            };
        }

        public async Task RunAsync()
        {
            Console.WriteLine("Welcome to command the command Center");
            Console.WriteLine("Enter --help-- to show you a list of commands");
            Console.WriteLine("Enter --help-- to show you a list of commands");

            while (IsOperational)
            {

                string command = Console.ReadLine().ToLower();
                _commandHistory.Add(command);

                if (_commands.ContainsKey(command))
                {
                    CommandsProcessed++;
                    _commands.TryGetValue(command, out ICommand command2);

                    await command2.ExecuteAsync(this);
                }

                else
                {

                    Console.WriteLine("invalid command, type 'help' to see available commands' list");
                    Console.WriteLine("Try again and type 'help' for options. /n");
                }

            }
        }
        public List<string> GetHistory()
        {
            return _commandHistory;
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
