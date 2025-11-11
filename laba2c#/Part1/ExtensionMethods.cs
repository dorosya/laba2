using System.Collections.Generic;
using Lab2_OPP.Part1_Operators;

namespace Lab2_OPP.Part1_Operators
{
    public static class ExtensionMethods
    {
        public static bool ContainsChar(this string str, char character)
        {
            return str.Contains(character);
        }

        public static OneDimensionalArray RemoveNegatives(this OneDimensionalArray array)
        {
            var positiveElements = new List<int>();
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] >= 0)
                {
                    positiveElements.Add(array[i]);
                }
            }
            return new OneDimensionalArray(positiveElements.ToArray());
        }
    }
}