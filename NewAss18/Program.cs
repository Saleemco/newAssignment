Console.WriteLine("Enter a word:");
string word = Console.ReadLine().ToLower();

int count = 0;

for (int i = 0; i < word.Length; i++)
{
    char letter = word[i];

    if (letter == 'a' || letter == 'e' || letter == 'i' || letter == 'o' || letter == 'u')
    {
        count++;
    }
}

Console.WriteLine("Number of vowels: " + count);