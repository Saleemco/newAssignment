// See https://aka.ms/new-console-template for more information
Console.WriteLine("Enter your first number!");
int num1 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Enter your second number!");
int num2 = Convert.ToInt32(Console.ReadLine());

for (int i = num1; i <= num2; i++)
{
    if(!( i % 2 == 0))
    {
        Console.WriteLine(i);
    }
}

