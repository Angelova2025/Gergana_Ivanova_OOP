using System;
using System.Collections.Generic;
using System.Text;

namespace zad5_interface
{
     class LibraryRobot : IRobot
    {
        private string name;
        public LibraryRobot (string name)
        {
            this.name = name;
        }
        public void Work()
        {
            Console.WriteLine($"{name} подрежда книги.");
        }
    }
}
