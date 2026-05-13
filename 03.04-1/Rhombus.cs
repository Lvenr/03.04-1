using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03._04_1
{
    using System;

    public class Rhombus : Shape
    {
        private double _side;
        private double _height;

        public Rhombus(double side, double height)
        {
            if (side <= 0 || height <= 0)
                throw new ArgumentException("Ввод должен быть больше нуля");
            if (height > side)
                throw new ArgumentException("Высота ромба не должна быть больше его стороны");
            _side = side;
            _height = height;
        }

        public override double CalculateArea()
        {
            return _side * _height;
        }

        public override double CalculatePerimeter()
        {
            return 4 * _side;
        }
    }

}
