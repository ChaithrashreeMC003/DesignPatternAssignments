using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapterFixMarksPattern
{
    public class Adapter : IMarksService
    {
        private readonly SchoolWithMarks _schoolMarks;
        private readonly SchoolWithScore _schoolScore;

        // Overloaded constructors
        public Adapter(SchoolWithMarks schoolMarks)
        {
            _schoolMarks = schoolMarks;
        }

        public Adapter(SchoolWithScore schoolScore)
        {
            _schoolScore = schoolScore;
        }

        public void DisplayMarks()
        {
            if (_schoolMarks != null)
                Console.WriteLine($"Student scored {_schoolMarks.Marks}");
            else if (_schoolScore != null)
                Console.WriteLine($"Student scored {_schoolScore.Score}");
            else
                Console.WriteLine("No valid marks data found.");
        }
    }
}
