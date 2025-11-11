using System;
using Lab2_OPP.Part2_Inheritance.Products;

namespace Lab2_OPP.Part2_Inheritance.Products
{
    public class Scanner : Technique
    {
        public int Resolution { get; set; }
        public string ScanType { get; set; }

        public Scanner(string name, string manufacturer, int year, string model,
                      decimal price, int warranty, int resolution, string scanType)
            : base(name, manufacturer, year, model, price, warranty)
        {
            Resolution = resolution;
            ScanType = scanType;
        }

        public void Scan()
        {
            Console.WriteLine($"Сканирование документа с разрешением {Resolution} DPI");
        }

        public override void Use()
        {
            Scan();
        }

        public override string ToString()
        {
            return base.ToString() + $", Разрешение: {Resolution} DPI, Тип сканирования: {ScanType}";
        }
    }
}