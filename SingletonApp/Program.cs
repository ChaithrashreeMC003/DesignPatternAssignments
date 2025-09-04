using SingletonApp;
using System;

namespace SingletonApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter App Name: ");
            string appName = Console.ReadLine();

           
            App.Initialize(appName);

            FirstClass first = new FirstClass();
            first.PrintAppName();

            SecondClass second = new SecondClass();
            second.PrintAppName();





            Console.WriteLine("Trying second initialization ");
            Console.Write("Enter another App Name: ");
            string newAppName = Console.ReadLine();

         
            App.Initialize(newAppName);

            first.PrintAppName();
            second.PrintAppName();

            Console.ReadKey();
        }
    }
}
