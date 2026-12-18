using System;
using System.Collections.Generic;
using System.Text;

namespace Akvelon_Coding_task_FizzBuzz
{
    internal class Result
    {
        public string s { get; set; } = string.Empty;
        public int Count { get; set; } = 0;

        public override string ToString()
        {
            return $"string: {s}\ncount: {Count}";
        }
    }
}
