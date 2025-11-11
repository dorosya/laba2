using System;
using System.Linq;

namespace Lab2_OPP.Part1_Operators
{
    public class OneDimensionalArray
    {
        private int[] array;

        public OneDimensionalArray(int size)
        {
            array = new int[size];
        }

        public OneDimensionalArray(int[] elements)
        {
            array = new int[elements.Length];
            Array.Copy(elements, array, elements.Length);
        }

        public int this[int index]
        {
            get
            {
                if (index < 0 || index >= array.Length)
                    throw new IndexOutOfRangeException("Индекс вне диапазона");
                return array[index];
            }
            set
            {
                if (index < 0 || index >= array.Length)
                    throw new IndexOutOfRangeException("Индекс вне диапазона");
                array[index] = value;
            }
        }

        public int Length => array.Length;

        public static OneDimensionalArray operator *(OneDimensionalArray a, OneDimensionalArray b)
        {
            if (a.array.Length != b.array.Length)
                throw new ArgumentException("Массивы должны быть одинаковой длины для умножения");

            OneDimensionalArray result = new OneDimensionalArray(a.array.Length);
            for (int i = 0; i < a.array.Length; i++)
            {
                result[i] = a[i] * b[i];
            }
            return result;
        }

        public static bool operator true(OneDimensionalArray arr)
        {
            return !arr.array.Any(x => x < 0);
        }

        public static bool operator false(OneDimensionalArray arr)
        {
            return arr.array.Any(x => x < 0);
        }

        public static explicit operator int(OneDimensionalArray arr)
        {
            return arr.array.Length;
        }

        public static bool operator ==(OneDimensionalArray a, OneDimensionalArray b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.array.SequenceEqual(b.array);
        }

        public static bool operator !=(OneDimensionalArray a, OneDimensionalArray b)
        {
            return !(a == b);
        }

        public static bool operator <(OneDimensionalArray a, OneDimensionalArray b)
        {
            return a.array.Sum() < b.array.Sum();
        }

        public static bool operator >(OneDimensionalArray a, OneDimensionalArray b)
        {
            return a.array.Sum() > b.array.Sum();
        }

        public override bool Equals(object obj)
        {
            return obj is OneDimensionalArray array && this == array;
        }

        public override int GetHashCode()
        {
            return array?.GetHashCode() ?? 0;
        }

        public override string ToString()
        {
            return $"Массив: [{string.Join(", ", array)}]";
        }
    }
}