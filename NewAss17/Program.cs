// /  Print Numbers Divisible by 3 and 5 Print numbers between 1 and 100
//     that are divisible by both 3 and 5.
 for (int i = 1; i <= 100; i++)
        {
            if (i % 3 == 0 && i % 5 == 0)
            {
                Console.WriteLine(i);
            }
        }