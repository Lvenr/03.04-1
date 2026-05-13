using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03._04_1
{
    using System;

    public abstract class Shape // интерфейс который задает правила для всех классов наследников (square circle) и реализовывает методы
                                // calculateArea() и calculatePerimetr()
    {
        public abstract double CalculateArea();

        public abstract double CalculatePerimeter();
    }

}
