using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_01_OOP.structs
{
    public struct seatLocation
    {
       public char row;
       public int col;
      public seatLocation(char row,int col)
        {
            this.row = row;
            this.col = col;
        }
        public override string ToString()
        {
            return $"{row}{col}";
        }
    }

}
