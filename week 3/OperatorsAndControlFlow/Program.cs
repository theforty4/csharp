namespace OperatorsAndControlFlow
{
    class Program
    {
        static void Main()
        {
int points = 10; 
points += 5;
points *= 2;
Console.WriteLine($"Final points: {points}");

bool atLeast25 = points >= 25;
Console.WriteLine($"At least 25 points: {atLeast25}");

int afterPost = points++;        // returns 30, then stores 31
Console.WriteLine($"points++ returned {afterPost}; points is now {points}");

int afterPre = ++points;         // stores 32, then returns 32
Console.WriteLine($"++points returned {afterPre}; points is now {points}");

        }
    }
}