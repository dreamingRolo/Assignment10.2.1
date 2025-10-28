/* Write a program in C# Sharp to find the +ve numbers from a list of 
 * numbers using where conditions in LINQ Query.
Input: { 2, -1, 3, -3, 10, -200}
Expected output: {2, 3, 10} */


class Program
{
    static void Main()
    {
        int[] numbers = { 2, -1, 3, -3, 10, -200 };

        var positiveNumbers = from n in numbers
                              where n > 0
                              select n;

        Console.WriteLine("Positive Numbers:");

        foreach (var num in positiveNumbers)
        {
            Console.Write(num + " ");
        }

        Console.WriteLine();
    }
}
