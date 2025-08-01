using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSP
{
    public class Car : Vehicle
    {
        public override void Drive()
        {
            Console.WriteLine($"{Name} the Car is driving smoothly on road.");
        }
    }
}
