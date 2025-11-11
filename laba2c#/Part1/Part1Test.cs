using System.Collections.Generic;
using Lab2_OPP.Part1_Operators;
class Part1Test
{
    public static void Test()
    {
        Console.WriteLine("=== ЧАСТЬ 1: Тестирование ===");

        // Создание массивов
        OneDimensionalArray arr1 = new OneDimensionalArray(new int[] { 1, 2, 3, 4, 5 });
        OneDimensionalArray arr2 = new OneDimensionalArray(new int[] { 2, 3, 4, 5, 6 });
        OneDimensionalArray arr3 = new OneDimensionalArray(new int[] { -1, 2, -3, 4, 5 });

        Console.WriteLine($"arr1: {arr1}");
        Console.WriteLine($"arr2: {arr2}");
        Console.WriteLine($"arr3: {arr3}");

        // Тестирование оператора *
        OneDimensionalArray multiplied = arr1 * arr2;
        Console.WriteLine($"\narr1 * arr2: {multiplied}");

        // Тестирование оператора приведения (int)
        int size = (int)arr1;
        Console.WriteLine($"\n(int)arr1: {size}");

        // Тестирование оператора ==
        Console.WriteLine($"\narr1 == arr2: {arr1 == arr2}");
        OneDimensionalArray arr4 = new OneDimensionalArray(new int[] { 1, 2, 3, 4, 5 });
        Console.WriteLine($"arr1 == arr4: {arr1 == arr4}");

        // Тестирование оператора <
        Console.WriteLine($"\narr1 < arr2: {arr1 < arr2}");

        // Тестирование методов расширения
        string testString = "Hello World!";
        char testChar = 'W';
        Console.WriteLine($"\nСтрока '{testString}' содержит символ '{testChar}': {testString.ContainsChar(testChar)}");

        OneDimensionalArray withoutNegatives = arr3.RemoveNegatives();
        Console.WriteLine($"arr3 после удаления отрицательных: {withoutNegatives}");

        Console.WriteLine();
    }
}