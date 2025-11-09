using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb3Polymorfism
{
    public class Square : Geometry
    {
        public double sideLength { get; set; }

        public Square()
        {
            sideLength = 5;
        }

        public override double Area()
        {
            return sideLength * sideLength;
        }
    }
    
}
