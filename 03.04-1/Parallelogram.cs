using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03._04_1
{
    using System;

    public class Parallelogram : Shape
    {
        private double _baseSide;
        private double _side;
        private double _height;

        public Parallelogram(double baseSide, double side, double height)
        {
            if (baseSide <= 0 || side <= 0 || height <= 0)
                throw new ArgumentException("Ввод должен быть больше нуля");
            if (height > side)
                throw new ArgumentException("Высота не должна превышать наклонную сторону");
            _baseSide = baseSide;
            _side = side;
            _height = height;
        }

        public override double CalculateArea()
        {
            return _baseSide * _height;
        }

        public override double CalculatePerimeter()
        {
            return 2 * (_baseSide + _side);
        }
    }

}
