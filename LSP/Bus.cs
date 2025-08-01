using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSP
{
    public class Bus : Vehicle
    {
        public override void Drive()
        {
            Console.WriteLine($"{Name} the Bus is picking up passengers.");
        }
    }
}
