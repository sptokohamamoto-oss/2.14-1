using System;
using System.Linq;

class Program 
{
    static void Main(string[] args) 
    {
        string[] array = { "aaa", "bbb", "ccc", "ddd", "abc" };

        if (array.Contains("aaa"))
        {
            Console.WriteLine("含んでいます");
        }
        else 
        {
            Console.WriteLine("含んでいません");
        }
    }
}