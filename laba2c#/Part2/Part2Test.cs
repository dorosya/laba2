using System;
using System.Collections.Generic;
using Lab2_OPP.Part2_Inheritance.Interfaces;
using Lab2_OPP.Part2_Inheritance.Products;

namespace Lab2_OPP.Part2_Inheritance
{
    public static class Part2Test
    {
        public static void Test()
        {
            Console.WriteLine("=== ЧАСТЬ 2: Тестирование наследования и полиморфизма ===");

            // Создание массива разнотипных объектов
            List<Product> products = new List<Product>
        {
            new Technique("Микроволновая печь", "Samsung", 2023, "MG23K3575AK", 25000m, 24),
            new Scanner("Сканер документов", "Canon", 2024, "CanoScan 9000F", 15000m, 12, 9600, "Планшетный"),
            new Computer("Игровой компьютер", "ASUS", 2024, "ROG Strix", 120000m, 36, "Intel i9", 32, 2000),
            new Tablet("Графический планшет", "Apple", 2024, "iPad Pro", 80000m, 12, 12.9f, "iPadOS", true),
            new Printer("Лазерный принтер", "HP", 2023, "LaserJet Pro", 30000m, 18, 25, false, "Тонер")
        };

            // Демонстрация полиморфизма
            Console.WriteLine("\n--- Вызов переопределенных методов ---");
            foreach (var product in products)
            {
                Console.WriteLine($"\n{product.GetType().Name}:");
                Console.WriteLine(product.ToString());
                product.DisplayInfo();
                product.Use();

                // Вызов методов, специфичных для каждого типа
                if (product is Scanner scanner)
                {
                    scanner.Scan();
                }
                else if (product is Computer computer)
                {
                    computer.RunProgram("Microsoft Word");
                }
                else if (product is Tablet tablet)
                {
                    tablet.TouchScreen();
                }
                else if (product is Printer printer)
                {
                    printer.Print();
                }
            }

            // Демонстрация работы с интерфейсом
            Console.WriteLine("\n--- Работа с интерфейсом ITechnique ---");
            List<ITechnique> techniques = new List<ITechnique>
        {
            new Scanner("Фотосканер", "Epson", 2023, "Perfection V600", 20000m, 12, 6400, "Планшетный"),
            new Computer("Офисный компьютер", "Dell", 2024, "OptiPlex", 50000m, 24, "Intel i5", 16, 512),
            new Tablet("Учебный планшет", "Samsung", 2024, "Galaxy Tab S9", 45000m, 12, 11.0f, "Android", false)
        };

            foreach (var technique in techniques)
            {
                Console.WriteLine($"\nМодель: {technique.Model}, Цена: {technique.Price:C}");
                technique.Use();
            }

            // Демонстрация бесплодного класса
            Console.WriteLine("\n--- Демонстрация бесплодного класса (Computer) ---");
            Computer myComputer = new Computer("Домашний компьютер", "Lenovo", 2024, "IdeaCentre", 60000m, 24, "AMD Ryzen 7", 16, 1000);
            Console.WriteLine(myComputer);
            myComputer.RunProgram("Visual Studio");

            Console.WriteLine();
        }
    }
}