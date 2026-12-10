using System;
using System.Collections.Generic;
using System.Text;

namespace zad5_interface
{
     class CleaningRobot : IRobot
    {
        private string name;
        public CleaningRobot(string name)
        {
            this.name = name;
        }
        public void Work()
        {
            Console.WriteLine($"{name} мие пода.");
        }
    }
}
