
Console.WriteLine("Enter a number:");
int number = int.Parse(Console.ReadLine());

int count = 0;

// convert negative to positive so digits can be counted
if (number < 0)
{
    number = -number;
}

for (; number > 0; number = number / 10)
{
    count++;
}

Console.WriteLine("The number of digits is: " + count);