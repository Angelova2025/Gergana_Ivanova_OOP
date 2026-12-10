using System;
using System.Collections.Generic;
using System.Text;

namespace zad2_inteface
{
     class CarDelivery : IDelivery
    {
        public void Deliver(string adress)
        {
            Console.WriteLine($" Доставка с автомобил до {adress}");
        }
    }
}
