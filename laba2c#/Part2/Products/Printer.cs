using System;
using Lab2_OPP.Part2_Inheritance.Products;

namespace Lab2_OPP.Part2_Inheritance.Products
{
    public class Printer : PrintingDevice
    {
        public string InkType { get; set; }

        public Printer(string name, string manufacturer, int year, string model,
                      decimal price, int warranty, int printSpeed, bool colorPrinting, string inkType)
            : base(name, manufacturer, year, model, price, warranty, printSpeed, colorPrinting)
        {
            InkType = inkType;
        }

        public override void Print()
        {
            Console.WriteLine($"Печать документа на принтере {Model}. Скорость: {PrintSpeed} стр/мин");
        }

        public override string ToString()
        {
            return base.ToString() + $", Тип чернил: {InkType}";
        }
    }
}