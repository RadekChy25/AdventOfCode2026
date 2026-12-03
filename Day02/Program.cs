
class Program
{
    static int CurrentIndex {get; set;}
    static int Distance {get; set;}
    static int NewIndex {get; set;}
    // The repeated waypoint to get the program running.
    static readonly string Waypoints = string.Concat(Enumerable.Repeat("roygbv", 10000));
    static void Main(string[] Args)
    {
        CurrentIndex = 0;
        Distance = 0;
        NewIndex = 0;

        char[] program = Reader();

        for(int i=0; i< program.Length; ++i)
        {
            // In case the next color is the same, add one to each value to not iterate through it again, and get stuck on the same waypoint.
            if(i > 0 && program[i] == program[i - 1])
            {
                NewIndex++;
                CurrentIndex++;
                Distance++;
            }
            Iteration(Waypoints, program[i]);
        }

        Console.WriteLine(Distance);
    }
    static void Iteration(string code, char color)
    {
        for(int i = NewIndex; i < code.Length; ++i)
        {
            if(code[i] == color)
            {
                NewIndex += i - CurrentIndex;
                break;
            }
        }

        Distance += NewIndex - CurrentIndex;
        Console.WriteLine($"CurrentDistance: {Distance}");
        CurrentIndex = NewIndex;
    }
    static char[] Reader()
    {
        char[] colors = [];
        try
        {
            StreamReader sr = new("./input.txt");
            string colorsString = sr.ReadLine()!;
            
            colors = colorsString.ToCharArray();

            sr.Close();
        }
        catch(Exception e)
        {
            Console.WriteLine(e);
        }

        return colors;
    }
}