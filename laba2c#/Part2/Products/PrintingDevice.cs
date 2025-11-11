using Lab2_OPP.Part2_Inheritance.Products;

namespace Lab2_OPP.Part2_Inheritance.Products
{
    public abstract class PrintingDevice : Technique
    {
        public int PrintSpeed { get; set; }
        public bool ColorPrinting { get; set; }

        protected PrintingDevice(string name, string manufacturer, int year, string model,
                               decimal price, int warranty, int printSpeed, bool colorPrinting)
            : base(name, manufacturer, year, model, price, warranty)
        {
            PrintSpeed = printSpeed;
            ColorPrinting = colorPrinting;
        }

        public abstract void Print();

        public override void Use()
        {
            Print();
        }

        public override string ToString()
        {
            return base.ToString() + $", Скорость печати: {PrintSpeed} стр/мин, Цветная печать: {ColorPrinting}";
        }
    }
}