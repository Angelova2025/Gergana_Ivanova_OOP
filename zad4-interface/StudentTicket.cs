using System;
using System.Collections.Generic;
using System.Text;

namespace zad4_interface
{
     class StudentTicket : ITicket
    {
      public int CalculatePrice(int count)
        {
            return count * 8;
        }
    }
}
