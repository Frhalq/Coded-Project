using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandConsole3
{
    internal interface ICommand
    {
        string name { get; }
        Task ExecuteAsync (CommandCenter center);

        

    }
}
