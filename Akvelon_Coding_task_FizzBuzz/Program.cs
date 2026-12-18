using System.Collections.Specialized;

namespace Akvelon_Coding_task_FizzBuzz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input1 = "Mary had Fizz little Buzz Fizz lamb, little Fizz Buzz had Fizz little lamb FizzBuzz fleece was Fizz as Buzz";
            string input2 = "a b c d e f g h i j k l m n o"; 
            string input3 = "one - two !!! three four"; 
            string input4 = "  &i x   iuytr "; 
            string input5 = " helllo etc 9 & _1 "; 


            FizzBuzzDetector detector = new FizzBuzzDetector();

            Result result = detector.getOverlappings(input1);

            Console.WriteLine(result);
        }
    }
}
