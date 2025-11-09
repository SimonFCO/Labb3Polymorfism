using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb3Polymorfism
{
    internal class Rectangle : Geometry
    {
        public double Length { get; set; }
        public double Width { get; set; }

        //This will set how long the length and width are on the rectangle
        public Rectangle()
        {
             Length = 5;
             Width = 3;
        }

        //This will calculate the area of the rectangle
        public override double Area()
        {
            return Length * Width;
        }
    }
}
