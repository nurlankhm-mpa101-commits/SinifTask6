using System;

namespace ConsoleApp1
{
    public class Program
    {

        public delegate void Logger(string message);


        #region Task1-1-1
        //public delegate bool NumberFilter(int n);
        #endregion
        #region Task2-2
        //public delegate int Compare(int a, int b);
        #endregion


        static void Main(string[] args)
        {
            LogMessage("This is simple answer.", LogToConsole);
            LogMessage("This message will be displayed over time.", LogWithTime);
            LogMessage("THIS MESSAGE IS IN CAPITAL LETTERS.", LogToUpper);
            LogMessage("This is the message to be written to the file.", LogToFile);
        }






        public static void LogMessage(string text, Logger logger)
        {
            logger(text);
        }
        public static void LogToConsole(string text)
        {
            Console.WriteLine(text);
        }

        public static void LogWithTime(string text)
        {
            Console.WriteLine($"{DateTime.Now}: {text}");
        }

        public static void LogToUpper(string text)
        {
            Console.WriteLine(text.ToUpper());
        }

        public static void LogToFile(string text)
        {
            Console.WriteLine("File yazıldı: " + text);
        }



        #region Task2-2-2
        //int[] arr = { 1, 2, 3, 4, 5, 6, 7 };

        //Compare numFilter = (a, b) => a.CompareTo(b);
        //CustomSort(arr, numFilter);
        //Console.WriteLine(string.Join(",", arr));


        //Compare numFilter1 = (a, b) => b.CompareTo(a);
        //CustomSort(arr, numFilter1);
        //Console.WriteLine(string.Join(",", arr));

        //Compare filter3 = (a, b) =>
        //{
        //    if (a % 2 != 0 && b % 2 == 0)
        //    {
        //        return -1;
        //    }
        //    if (a % 2 == 0 && b % 2 != 0)
        //    {
        //        return 1;
        //    }
        //    return a.CompareTo(b);
        //};
        //CustomSort(arr, filter3);
        //Console.WriteLine(String.Join(",", arr));

        //Compare filter4 = (a, b) => Math.Abs(a).CompareTo(Math.Abs(b));
        //CustomSort(arr, filter4);
        //Console.WriteLine(String.Join(",", arr));
        #endregion
        #region Task1
        //int[] num = { 1, 2, 3, 4, 5, 6, 7 };

        //NumberFilter oddNumber = n => n % 2 == 1;
        //List<int> odNum = FindNumber(num, oddNumber);
        //Console.WriteLine(string.Join(",", odNum));

        //NumberFilter evenNumber = n => n % 2 == 0;
        //List<int> evNum = FindNumber(num, evenNumber);
        //Console.WriteLine(string.Join(",", evNum));

        //NumberFilter BigNumber = n => n > 0;
        //List<int> biNum = FindNumber(num, BigNumber);
        //Console.WriteLine(string.Join(",", biNum));
        #endregion
    }

    #region Task2
    //public static void CustomSort(int[] arr, Compare cmp)
    //{
    //    Array.Sort(arr, new Comparison<int>((x, y) => cmp(x, y)));
    //}
    #endregion
    #region Task1-1
    //public static List<int> FindNumber(int[] num, NumberFilter filter)
    //{
    //    List<int> result = new List<int>();
    //    foreach (int n in num)
    //    {
    //        if (filter(n))
    //        {
    //            result.Add(n);
    //        }
    //    }
    //    return result;

    //}
    #endregion
}
