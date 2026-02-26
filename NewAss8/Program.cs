Console.WriteLine("Enter a number:");
int number = int.Parse(Console.ReadLine());

int reverse = 0;

// make number positive if it is negative
bool isNegative = number < 0;
if (isNegative)
{
    number = -number;
}

for (; number > 0; number = number / 10)
{
    int digit = number % 10;   
    reverse = reverse * 10 + digit; 
}


if (isNegative)
{
    reverse = -reverse;
}

Console.WriteLine("Reversed number is: " + reverse);