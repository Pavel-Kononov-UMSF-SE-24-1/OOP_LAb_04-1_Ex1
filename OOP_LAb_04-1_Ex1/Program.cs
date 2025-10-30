using System;

namespace Figures
{
    // iнтерфейс IParent описує правильнi тривимiрнi фiгури
    interface IParent
    {
        string Info();          // iнформацiя про фiгуру
        double Metod1();        // Площа повної поверхнi
        double Metod2();        // об'єм (об’єм)
    }

    // Клас Child1 (тетраедр)
    class Child1 : IParent, IComparable<Child1>
    {
        private double pole1;  

        public Child1(double pole1)
        {
            this.pole1 = pole1;
        }

        public string Info()
        {
            return $"Тетраедр: ребро = {pole1:F2}";
        }

        // Площа повної поверхнi тетраедра
        public double Metod1()
        {
            return Math.Sqrt(3) * Math.Pow(pole1, 2);
        }

        // об'єм тетраедра
        public double Metod2()
        {
            return Math.Pow(pole1, 3) / (6 * Math.Sqrt(2));
        }

        // Реалiзацiя стандартного iнтерфейсу IComparable
        public int CompareTo(Child1 other)
        {
            return this.Metod2().CompareTo(other.Metod2());
        }
    }

    // Клас Child2 (куб)
    class Child2 : IParent, IComparable<Child2>
    {
        private double pole1;   // довжина ребра

        public Child2(double pole1)
        {
            this.pole1 = pole1;
        }

        public string Info()
        {
            return $"Куб: ребро = {pole1:F2}";
        }

        // Площа повної поверхнi куба
        public double Metod1()
        {
            return 6 * Math.Pow(pole1, 2);
        }

        // об'єм куба
        public double Metod2()
        {
            return Math.Pow(pole1, 3);
        }

        // Реалiзацiя стандартного iнтерфейсу IComparable
        public int CompareTo(Child2 other)
        {
            return this.Metod2().CompareTo(other.Metod2());
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            IParent[] figures = new IParent[5]; 

            for (int i = 0; i < figures.Length; i++)
            {
                double edge = rnd.Next(1, 11); 
                bool isTetra = rnd.Next(2) == 0; 

                if (isTetra)
                    figures[i] = new Child1(edge);
                else
                    figures[i] = new Child2(edge);
            }

            // Вивiд iнформацiї про кожен об'єкт
            foreach (var fig in figures)
            {
                Console.WriteLine(fig.Info());
                Console.WriteLine($"Площа повної поверхнi: {fig.Metod1():F3}");
                Console.WriteLine($"об'єм: {fig.Metod2():F3}");
                Console.WriteLine(new string('-', 40));
            }

            Console.ReadLine();
        }
    }
}
