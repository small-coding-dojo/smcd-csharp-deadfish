namespace Deadfish.Logic;

public class Deadfish
{
    public static int[] Parse(string input)
    {        
        var parser = new Parser();
        return parser.Parse(input);
    }
}
