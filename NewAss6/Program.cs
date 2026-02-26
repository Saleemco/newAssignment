Console.WriteLine("Enter N!");
int N = Convert.ToInt32(Console.ReadLine());


int factorial = 1;

for (int i = 1; i <= N; i++)
{
    factorial *= i;
}
Console.WriteLine($"The factorial of {N} is: {factorial}");