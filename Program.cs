using System;
class Program
{
    static void Main()
    {
        mynum();
    }
    static void mynum()
    {
        Console.WriteLine("enter a first number:");
        int num1=int.Parse(Console.ReadLine());
        Console.WriteLine("enter a second number:");
        int num2 = int.Parse(Console.ReadLine());
        if (num1 > num2)
            Console.WriteLine("num1 is greater");
        else if (num1 < num2)
            Console.WriteLine("num2 is greater");
        else
            Console.WriteLine("both are equal");
    }
}
