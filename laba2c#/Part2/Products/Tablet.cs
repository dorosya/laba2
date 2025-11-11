using System;
using Lab2_OPP.Part2_Inheritance.Products;

namespace Lab2_OPP.Part2_Inheritance.Products
{
    public class Tablet : Technique
    {
        public float ScreenSize { get; set; }
        public string OS { get; set; }
        public bool HasStylus { get; set; }

        public Tablet(string name, string manufacturer, int year, string model,
                     decimal price, int warranty, float screenSize, string os, bool hasStylus)
            : base(name, manufacturer, year, model, price, warranty)
        {
            ScreenSize = screenSize;
            OS = os;
            HasStylus = hasStylus;
        }

        public void TouchScreen()
        {
            Console.WriteLine($"Сенсорное управление планшета {Model} с экраном {ScreenSize}\"");
        }

        public override void Use()
        {
            TouchScreen();
        }

        public override string ToString()
        {
            return base.ToString() + $", Экран: {ScreenSize}\", ОС: {OS}, Стилус: {HasStylus}";
        }
    }
}