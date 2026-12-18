using System;
using System.Collections.Generic;
using System.Text;

namespace Akvelon_Coding_task_FizzBuzz
{
    internal class FizzBuzzDetector
    {
        private bool Alphanumeric(char c)
        {
            return (c >= 'a' && c <= 'z')
                || (c >= 'A' && c <= 'Z')
                || (c >= '0' && c <= '9');
        }

        public Result getOverlappings(string s)
        {
            Result result = new Result();

            int countAlphanumericWords = 0;

            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] != ' ')
                {
                    string word = "";
                    bool isAlphanumeric = false;

                    int j = i;
                    while (j < s.Length && s[j] != ' ')
                    {
                        isAlphanumeric |= Alphanumeric(s[j]);
                        word += s[j];
                        j++;
                    }

                    if (isAlphanumeric)
                    {
                        countAlphanumericWords++;

                        if (countAlphanumericWords % 3 == 0 && countAlphanumericWords % 5 == 0)
                        {
                            result.Count++;
                            result.s += "FizzBuzz";
                        }
                        else if (countAlphanumericWords % 3 == 0)
                        {
                            result.Count++;
                            result.s += "Fizz";
                        }
                        else if (countAlphanumericWords % 5 == 0)
                        {
                            result.Count++;
                            result.s += "Buzz";
                        }
                        else
                        {
                            result.s += word;
                        }
                    }
                    i = j - 1;
                }
                else
                {
                    result.s += s[i];
                }
            }

            

            return result;
        }
    }
}
