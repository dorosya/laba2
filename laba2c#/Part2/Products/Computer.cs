using System;
using Lab2_OPP.Part2_Inheritance.Products;

namespace Lab2_OPP.Part2_Inheritance.Products
{
    public sealed class Computer : Technique
    {
        public string Processor { get; set; }
        public int RAM { get; set; }
        public int Storage { get; set; }

        public Computer(string name, string manufacturer, int year, string model,
                       decimal price, int warranty, string processor, int ram, int storage)
            : base(name, manufacturer, year, model, price, warranty)
        {
            Processor = processor;
            RAM = ram;
            Storage = storage;
        }

        public void RunProgram(string programName)
        {
            Console.WriteLine($"Запуск программы: {programName} на компьютере {Model}");
        }

        public override void Use()
        {
            RunProgram("Базовая система");
        }

        public override string ToString()
        {
            return base.ToString() + $", Процессор: {Processor}, ОЗУ: {RAM}GB, Память: {Storage}GB";
        }
    }
}