using System;

namespace OOP_delegate_3_with_delegate
{
    public delegate void Print(int Num);
    public class Utils
    {
        Random r = new Random();
        public void Generate(int count, Print method)
        {
            for (int i = 0; i < count; i++)
            {
                method(r.Next(10));
            }
        }
        class Program
        {
            static void Show(int output)
            {
                Console.WriteLine(output);
            }
            static void Main()
            {
                Utils z = new Utils();
                Print metod = Show;
                int count = 5;
                z.Generate(count, metod);
                Console.ReadLine();
            }
        }
    }
}