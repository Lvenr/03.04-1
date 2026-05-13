using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03._04_1
{
    using System;

    public class Trapezoid : Shape
    {
        private double _baseA;
        private double _baseB;
        private double _sideC;
        private double _sideD;
        private double _height;

        public Trapezoid(double baseA, double baseB, double sideC, double sideD, double height)
        {
            if (baseA <= 0 || baseB <= 0 || sideC <= 0 || sideD <= 0 || height <= 0)
                throw new ArgumentException("Ввод должен быть больше нуля");
            _baseA = baseA;
            _baseB = baseB;
            _sideC = sideC;
            _sideD = sideD;
            _height = height;
        }

        public override double CalculateArea()
        {
            return 0.5 * (_baseA + _baseB) * _height;
        }

        public override double CalculatePerimeter()
        {
            return _baseA + _baseB + _sideC + _sideD;
        }
    }

}
