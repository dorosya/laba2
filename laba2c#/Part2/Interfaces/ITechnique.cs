namespace Lab2_OPP.Part2_Inheritance.Interfaces
{
    public interface ITechnique
    {
        string Model { get; set; }
        decimal Price { get; set; }
        void Use();
    }
}