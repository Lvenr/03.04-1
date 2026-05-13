namespace _03._04_1
{
    using System;
    using System.Globalization;

    public class Program
    {
        public static void Main()
        {
            while (true)
            {

                Console.WriteLine("Выйти? 1 - да 2 - нет");
                int answer = int.Parse(Console.ReadLine());
                if (answer == 1)
                {
                    break;
                }
                CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture; // выбесило что вводить обязательно через запятую
                CompositeShape compositeShape = new CompositeShape();


                // Квадрат
                Console.Write("Стороны квадрата: ");
                double squareSide = Convert.ToDouble(Console.ReadLine());
                Square square = new Square(squareSide);
                compositeShape.AddShape(square);

                // Круг
                Console.Write("Радиус круга: ");
                double circleRadius = Convert.ToDouble(Console.ReadLine());
                Circle circle = new Circle(circleRadius);
                compositeShape.AddShape(circle);

                // площадь
                double totalArea = compositeShape.CalculateArea();
                Console.WriteLine($"\nПлощадь квадрата: {square.CalculateArea():0.00}"); // 0.00 сулжит для вывода плавающей точки (для точного расчета)
                Console.WriteLine($"Площадь круга: {circle.CalculateArea():0.00}");
                Console.WriteLine($"Общая площадь составной фигуры: {totalArea:0.00}");

                Console.ReadKey();
            }
        }
    }

}
