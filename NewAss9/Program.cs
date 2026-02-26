Console.WriteLine("Enter a number:");
int number = int.Parse(Console.ReadLine());

int original = number;
int reverse = 0;

for (; number > 0; number = number / 10)
{
    int digit = number % 10;
    reverse = reverse * 10 + digit;
}

if (original == reverse)
{
    Console.WriteLine("It is a palindrome number");
}
else
{
    Console.WriteLine("It is NOT a palindrome number");
}