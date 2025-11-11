using System;

namespace Lab2_OPP.Part2_Inheritance.Products
{
    public abstract class Product
    {
        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public int Year { get; set; }

        protected Product(string name, string manufacturer, int year)
        {
            Name = name;
            Manufacturer = manufacturer;
            Year = year;
        }

        public abstract void DisplayInfo();

        public virtual void Use()
        {
            Console.WriteLine($"Используется товар: {Name}");
        }

        public override string ToString()
        {
            return $"Тип: {GetType().Name}, Название: {Name}, Производитель: {Manufacturer}, Год: {Year}";
        }

        public override bool Equals(object obj)
        {
            return obj is Product product &&
                   Name == product.Name &&
                   Manufacturer == product.Manufacturer &&
                   Year == product.Year;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, Manufacturer, Year);
        }
    }
}