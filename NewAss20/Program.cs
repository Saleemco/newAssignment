Console.WriteLine("--- Welcome back ---");

bool loggedIn = true;
while (loggedIn)
{
    Console.WriteLine("1. Deposit \n2. Withdraw \n3. Check Balance \n4. Exit");
    int choice = int.Parse(Console.ReadLine());

    double balance = 0;
    switch (choice)
    {
        case 1:
            Console.Write("Enter amount to deposit ");
            double AmountToDeposit = double.Parse(Console.ReadLine());
            balance += AmountToDeposit;
            Console.WriteLine($"balance is {balance}");
            break;
        case 2:
            Console.Write("Enter amount to withdraw ");
            double AmountToWithdraw = double.Parse(Console.ReadLine());
            if (balance > 0)
                balance -= AmountToWithdraw;
            else
                Console.WriteLine("Insufficient balance");
            break;
        case 3:
            Console.WriteLine($"Your balance is {balance}");
            break;
        case 4:
            loggedIn = false;
            break;
        default:
            Console.WriteLine("Invalid input");
            break;
    }
}