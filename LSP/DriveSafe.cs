using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSP
{
    public class DriveService
    {
        public void StartDriving(Vehicle vehicle)
        {
            vehicle.Drive(); 
        }
    }
}
