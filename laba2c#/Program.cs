using Lab2_OPP.Part1_Operators;
using Lab2_OPP.Part2_Inheritance;

namespace Lab2_OPP
{
    class Program
    {
        static void Main(string[] args)
        {
            Part1Test.Test();
            Part2Test.Test();

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}