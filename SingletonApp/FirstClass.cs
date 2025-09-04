using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingletonApp
{
    public class FirstClass
    {
        public void PrintAppName()
        {
            Console.WriteLine("App Name: " + App.Instance.Name);
        }
    }
}
