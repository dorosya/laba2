using System;
using Lab2_OPP.Part2_Inheritance.Interfaces;
using Lab2_OPP.Part2_Inheritance.Products;

namespace Lab2_OPP.Part2_Inheritance.Products
{
    public class Technique : Product, ITechnique
    {
        public string Model { get; set; }
        public decimal Price { get; set; }
        public int Warranty { get; set; }

        public Technique(string name, string manufacturer, int year, string model, decimal price, int warranty)
            : base(name, manufacturer, year)
        {
            Model = model;
            Price = price;
            Warranty = warranty;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Техника: {Name} {Model}, Цена: {Price:C}, Гарантия: {Warranty} мес.");
        }

        public override void Use()
        {
            Console.WriteLine($"Включена техника: {Name} {Model}");
        }

        public override string ToString()
        {
            return base.ToString() + $", Модель: {Model}, Цена: {Price:C}, Гарантия: {Warranty} мес.";
        }

        public override bool Equals(object obj)
        {
            return obj is Technique technique &&
                   base.Equals(obj) &&
                   Model == technique.Model &&
                   Price == technique.Price &&
                   Warranty == technique.Warranty;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), Model, Price, Warranty);
        }
    }
}