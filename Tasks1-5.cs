//TASK 1
Console.WriteLine("Enter you name:");
string name = Console.ReadLine();
Console.WriteLine("Enter you age:");
string ageInput = Console.ReadLine();
int age = int.Parse(ageInput);
int newAge = age + 5;
Console.WriteLine($"Hello, {name}. In 5 years you will be {newAge} years old.");
//TASK 2
Console.WriteLine("Enter your Age!:");
string userInput = Console.ReadLine();
int userAge = int.Parse(userInput);
if (userAge < 0 || userAge > 110)
{
    Console.WriteLine("Invalid age entered.");
}
else if (userAge < 13)
{
    Console.WriteLine("You are a child.");
}
else if (userAge < 19)
{
    Console.WriteLine("You are a teenager.");
}
else
{
    Console.WriteLine("You are a senior citizen.");
}

//TASK 3
Console.WriteLine("Enter any number:");
string numberInput = Console.ReadLine();
int number = int.Parse(numberInput);
if (number % 2 == 0)
{
    Console.WriteLine("The number is even.");
}
else if (number % 2 != 0)
{
    Console.WriteLine("The number is odd.");
}
else (number == 0)
{
    Console.WriteLine("The number is zero.");
}
//TASK 4
Console.WriteLine("Enter a year:");
string yearInput = Console.ReadLine();
int year = int.Parse(yearInput);
if (year % 400 == 0)
{
    Console.WriteLine($"{year} is a leap year.");
}
else if (year % 100 == 0)
{
    Console.WriteLine($"{year} is not a leap year.");
}
else if (year % 4 == 0)
{
    Console.WriteLine($"{year} is a leap year.");
}
else
{
    Console.WriteLine($"{year} is not a leap year.");
}
//TASK 5
Console.WriteLine("Enter number:");
string numInput = Console.ReadLine();
int num = int.Parse(numInput);
if (num % 2 == 0) ;
{
    Console.WriteLine("The number is even.");
}
else
{
    Console.WriteLine("The number is odd.");
}
//TASK 6
