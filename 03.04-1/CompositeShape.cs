using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03._04_1
{
    using System.Collections.Generic;

    public class CompositeShape //хранит лист со всеми фигурами куда можно в любой момент времени добавить любую фигуру для расчета
                                //и ему пофек простая эта фигура или сложная
    {
        private List<Shape> _shapes;

        public CompositeShape()  // сам лист с фигурами
        {
            _shapes = new List<Shape>();
        }

        public void AddShape(Shape shape)
        {
            if (shape != null)
            {
                _shapes.Add(shape);
            }
        }

        public double CalculateArea()
        {
            double totalArea = 0;
            foreach (Shape shape in _shapes)
            {
                totalArea += shape.CalculateArea();
            }
            return totalArea;
        }
    }

}
