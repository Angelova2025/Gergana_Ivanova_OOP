using System;
using System.Collections.Generic;
using System.Text;

namespace Gergana_I_OOP_interface
{
     class Cat : IAnimal
    {
        public void MakeSound()
        {
            Console.WriteLine("May!");
        }
    }
}
