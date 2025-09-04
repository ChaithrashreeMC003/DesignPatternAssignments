using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingletonApp
{
    public sealed class App
    {
        private static Lazy<App> _instance;
        public string Name { get; private set; }

        private App(string name)
        {
            Name = name;
        }

        // Initialize only once with user input
        public static void Initialize(string name)
        {
            if (_instance == null)
            {
                _instance = new Lazy<App>(() => new App(name));
                Console.WriteLine($"App initialized with name: {name}");
            }
            else
            {
                Console.WriteLine($"Ignored! App is already initialized with name: {Instance.Name}");
            }
        }

        public static App Instance
        {
            get
            {
                if (_instance == null)
                {
                    throw new InvalidOperationException("App is not initialized. Call Initialize() first.");
                }
                return _instance.Value;
            }
        }
    }
}
