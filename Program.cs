using System;
namespace ControlFlowDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            if (10 > 5)
            {
                Console.WriteLine("Executing Statment1");
                Console.WriteLine("Executing Statment2");
            }
            else
            {
                Console.WriteLine("Executing Statment3");
                Console.WriteLine("Executing Statment4");
            }

            Console.WriteLine("Executing Statment5");
            Console.ReadKey();
        }
    }
}