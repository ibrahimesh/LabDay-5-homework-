using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabDay_5__home_
{
    class Rectangle
    {
       
        private double _width;
        private double _height;

        
        public void SetWidth(double w)
        {
            if (w > 0)
                _width = w;
            else
                Console.WriteLine("Width must be greater than 0!");
        }

        
        public void SetHeight(double h)
        {
            if (h > 0)
                _height = h;
            else
                Console.WriteLine("Height must be greater than 0!");
        }

       
        public double CalculateArea()
        {
            return _width * _height;
        }
    }

}
