
class Program
{
    static void Main(string[] Args)
    {
        int[] codes = Reader();

        var counts = codes.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());

        var orderedNumbers = from count in counts orderby count.Value descending select count.Key;
        var orderedNumsList = orderedNumbers.ToList();

        // Part 1
        
        int result = 1;
        for(int i = 0; i <3; ++i)
        {
            result *= orderedNumsList[i];
        }

        Console.WriteLine($"Part 1 result: {result}");

        // Part 2
        
        int result2 = 1;
        for(int i = 1; i < 4; ++i)
        {
            result2 *= orderedNumsList[^i];
        }
        Console.WriteLine($"Part 2 result: {result2}");
    }
    static int[] Reader()
    {
        List<int> numbers = [];
        try
        {
            StreamReader sr = new("./input.txt");
            string? code = sr.ReadLine();
            while(code != null)
            {
                numbers.Add(int.Parse(code));
                code = sr.ReadLine();
            } 
            sr.Close();
        }
        catch(Exception e)
        {
            Console.WriteLine(e);
        }
        return [.. numbers];
    }
}