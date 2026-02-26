// Sum Until User Enters 0 Keep asking the user to enter numbers. Stop
//     when they enter 0. Display the total sum.
Console.WriteLine("Enter number,");
int num = int.Parse(Console.ReadLine());
int sum = 0;
while (num != 0)
{
    sum+= num;
    Console.WriteLine("Enter number");

    num = int.Parse(Console.ReadLine());


}

Console.WriteLine("The sum is " + sum);
