using System;
using System.Collections.Generic;
using System.Text;

namespace zad3_interface
{
     class Coin : IReward
    {
        public int GetPoints()
        {
            return 5;
        }
    }
}
