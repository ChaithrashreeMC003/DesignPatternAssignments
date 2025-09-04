using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapterFixMarksPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var marks = new SchoolWithMarks { Marks = 90 };
            IMarksService adapter = new Adapter(marks);
            adapter.DisplayMarks();

            var score = new SchoolWithScore { Score = 85 };
            IMarksService adapter2 = new Adapter(score);
            adapter2.DisplayMarks();
        }
    }
}
