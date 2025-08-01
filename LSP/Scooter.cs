using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSP
{
    public class Scooter : Vehicle
    {
        public override void Drive()
        {
            Console.WriteLine($"{Name} the Scooter is zipping through traffic.");
        }
    }
}
