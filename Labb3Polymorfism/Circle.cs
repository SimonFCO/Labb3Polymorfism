using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb3Polymorfism
{
    internal class Circle : Geometry
    {
        public double Radius { get; set; }
        //This is the constructor which sets the value of the radius
        public Circle()
        {
            Radius = 4;
        }
        //This is what calculates the area of the circle
        public override double Area()
        {
            return Math.PI * Radius * Radius;
        }
    }
}
