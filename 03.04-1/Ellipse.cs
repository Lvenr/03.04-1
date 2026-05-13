using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03._04_1
{
    using System;

    public class Ellipse : Shape
    {
        private double _majorAxis;
        private double _minorAxis;

        public Ellipse(double majorAxis, double minorAxis)
        {
            if (majorAxis <= 0 || minorAxis <= 0)
                throw new ArgumentException("Ввод должен быть больше нуля");
            _majorAxis = majorAxis;
            _minorAxis = minorAxis;
        }

        public override double CalculateArea()
        {
            return Math.PI * _majorAxis * _minorAxis;
        }

        public override double CalculatePerimeter()
        {
            return Math.PI * (3 * (_majorAxis + _minorAxis) - Math.Sqrt((3 * _majorAxis + _minorAxis) * (_majorAxis + 3 * _minorAxis)));
        }
    }

}
