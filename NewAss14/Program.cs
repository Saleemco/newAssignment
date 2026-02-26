int number;
int positiveCount = 0;
int negativeCount = 0;
int zeroCount = 0;

        for (int i = 1; i <= 10; i++)
        {
            Console.Write("Enter number " + i + ": ");
            number = Convert.ToInt32(Console.ReadLine());

            if (number > 0)
            {
                positiveCount++;
            }
            else if (number < 0)
            {
                negativeCount++;
            }
            else
            {
                zeroCount++;
            }
        }

        Console.WriteLine("Positive numbers: " + positiveCount);
        Console.WriteLine("Negative numbers: " + negativeCount);
        Console.WriteLine("Zero numbers: " + zeroCount);