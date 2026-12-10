using System;
using System.Collections.Generic;
using System.Text;

namespace zad2_inteface
{
     class BisycleDelivery : IDelivery
    {
        public void Deliver(string adress)
        {
            Console.WriteLine($" Доставка с велосипед до {adress}");
        }
    }
}
