namespace Lesson_12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите радиус окружности");
            double r = Convert.ToDouble(Console.ReadLine());
            double lengs = Circle.GetLengs(r);
            double squere = Circle.GetSquare(r);
            bool include = Circle.CircleInclude(r);
            Console.WriteLine($"{lengs} \n{squere} \n{include}");
            Console.ReadKey();
        }
    }
}
