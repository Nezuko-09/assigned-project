// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
Console.WriteLine("input a word of your choice");
var word = Console.ReadLine()!.ToLower();
bool isFound = false;
for (int a = 0  ; a < word.Length; a++)
{
    char d = word[a];
    for(int b = 0; b < word.Length ; b++)
    {
        if (a != b)
     {
        if ( d == word[b])
        {
            isFound = true;
            break;
        }
     }
    }
    if(isFound == false)
    {
        Console.WriteLine($"{d} is the first non-repeating letter");
        break;
    }
    }
