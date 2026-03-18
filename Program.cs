using static System.Console;
namespace RPGInventory
{
    class Program
    {
        static void Main()
        {
            Item sword = new Item("Excalibur",1,100.0f);
            WriteLine($"Name: {sword.Name}");
            WriteLine($"Quantity:{sword.Quantity}");
            WriteLine($"Value:{sword.Value}");
        }
    }
}