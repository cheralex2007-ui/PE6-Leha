using System;

namespace OOP_delegate_3_no_delegate
{
    public class Utils
    {
        Random r = new Random();
        public void Generate(int count)
        {
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(r.Next(10));
            }
        }
    }
    class Program
    {
        static void Main()
        {
            Utils z = new Utils();
            z.Generate(5);
            Console.ReadLine();
        }
    }
}