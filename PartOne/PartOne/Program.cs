using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PartOne
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string userName = "Guest";
            bool isOperational = true;
            int commandProcessed = 0;

            Console.WriteLine("Enter --help-- to show you a list of commands ");
            while (isOperational)
            {
               
                string command = Console.ReadLine().ToLower();
                

                switch (command)
                {
                    case "help":
                        showHelp();
                        commandProcessed++;
                        break;

                    case "set_name":
                        userName = SetUserName();
                        commandProcessed++;
                        break;

                    case "status":
                        ShowStatus(userName, isOperational, commandProcessed);
                        commandProcessed++;
                        break;
                    case "exit":
                        isOperational = false;
                        Console.WriteLine("Goodbye");
                        break;
                    default:
                        Console.WriteLine("Invalid command. Type 'help' to see the available commands.");
                        break;

                }
            }

        }

      static void showHelp()
        {
            Console.WriteLine("Available commands:");
            Console.WriteLine("  help      - Show this help list");
            Console.WriteLine("  set_name  - Change your user name");
            Console.WriteLine("  status    - Show current status");
            Console.WriteLine("  exit      - Exit the command console");
        }

        static string SetUserName()
        {
            Console.Write("Enter your new name: ");
            string newName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(newName))
            {
                Console.WriteLine("Invalid name. Keeping previous name.");
                return "Guest";
            }

            Console.WriteLine($"Username updated to: {newName}");
            return newName;
        }

        static void ShowStatus(string userName, bool isOperational, int commandProcessed)
        {
            Console.WriteLine("\n--- App Status ---");
            Console.WriteLine($"User Name: {userName}");
            Console.WriteLine($"App Running: {isOperational}");
            Console.WriteLine($"Commands Processed: {commandProcessed}");
        }
    }

}
