nt number;
int largest = 0;

        for (int i = 1; i <= 5; i++)
        {
            Console.Write("Enter number " + i + ": ");
            number = Convert.ToInt32(Console.ReadLine());

            if (i == 1)
            {
                largest = number; 
            }
            else
            {
                if (number > largest)
                {
                    largest = number;     
                    
                }
            }
        }

        Console.WriteLine("The largest number is: " + largest);