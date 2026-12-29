using System;
using System.IO;
using System.Security.Claims;

class Program
{
    const string PATH = "../../../source.txt";
    static List<string> listOfNums = new List<string>();
    static bool[] isUsed;
    static string longestExpression = string.Empty;

    static void Main(string[] args)
    {
        listOfNums = File.ReadAllLines(PATH).ToList();
        isUsed = new bool[listOfNums.Count];
        for (int i = 0; i < listOfNums.Count; i++)
        {
            isUsed[i] = true;
            FindLongestExpression(listOfNums[i]);
            isUsed[i] = false;
        }
        Console.WriteLine(longestExpression);
    }

    static void FindLongestExpression(string expression)
    {
        if (expression.Length > longestExpression.Length)
        {
            longestExpression = expression;
        }

        for (int i = 0; i < listOfNums.Count; i++)
        {
            string lastOfExpression = expression.Substring(expression.Length - 2, 2);
            string firstOfNum = listOfNums[i].Substring(0, 2);
            if (!isUsed[i] && lastOfExpression == firstOfNum)
            {
                isUsed[i] = true;
                FindLongestExpression(expression + listOfNums[i].Substring(2));
                isUsed[i] = false;
            }
        }
    }
}