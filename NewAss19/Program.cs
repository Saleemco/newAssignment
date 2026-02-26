int[] numbers = { 5, 12, 8, 20, 3 };

int largest = numbers[0]; // assume first element is largest

for (int i = 1; i < numbers.Length; i++)
{
    if (numbers[i] > largest)
    {
        largest = numbers[i];
    }
}

Console.WriteLine("Largest number is: " + largest);