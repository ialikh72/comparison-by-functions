C# Number Comparison Program
Description

This is a simple C# console program that asks the user to enter two numbers and compares them.
The program determines which number is greater or if both numbers are equal.

How the Program Works

The Main() method calls the mynum() method.

The mynum() method:

Prompts the user to enter the first number.

Prompts the user to enter the second number.

The program compares both numbers using if, else if, and else.

It prints one of the following results:

num1 is greater

num2 is greater

both are equal

Code Explanation
Main Method

The program starts from the Main() method which calls the mynum() function.

static void Main()
{
    mynum();
}
mynum Method

This method:

Takes two numbers from the user

Compares them

Displays the result

static void mynum()
{
    Console.WriteLine("enter a first number:");
    int num1 = int.Parse(Console.ReadLine());

    Console.WriteLine("enter a second number:");
    int num2 = int.Parse(Console.ReadLine());

    if (num1 > num2)
        Console.WriteLine("num1 is greater");
    else if (num1 < num2)
        Console.WriteLine("num2 is greater");
    else
        Console.WriteLine("both are equal");
}
Example Output
enter a first number:
10
enter a second number:
20
num2 is greater
Requirements

.NET SDK

Any C# compiler or IDE (Visual Studio, VS Code)

Concepts Used

Methods (Functions)

User Input (Console.ReadLine)

Type Conversion (int.Parse)

Conditional Statements (if-else)
