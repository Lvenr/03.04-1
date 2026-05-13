using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03._04_1
{
    using System;

    public class Square : Shape
    {
        private double _side;

        public Square(double side)
        {
            if (side <= 0)
                throw new ArgumentException("Ввод должен быть больше нуля");
            _side = side;
        }

        public override double CalculateArea()
        {
            return _side * _side;
        }

        public override double CalculatePerimeter()
        {
            return 4 * _side;
        }
    }

}
