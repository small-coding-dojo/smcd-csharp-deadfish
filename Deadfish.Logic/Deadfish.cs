namespace Deadfish.Logic;

public class Deadfish
{
    public static int[] Parse(string input)
    {
        var commandStack = new Stack<char>(input.Reverse());

        var value = 0;
        var result = new List<int>();
        while (commandStack.Any())
        {
            var character = commandStack.Pop();
            if(character == 'd')
            {
                value--;
            }
            if(character == 'i')
            {
                value++;
            }
            if(character == 's')
            {
                value *= value;
            }
            if(character == 'o')
            {
                result.Add(value);
            }
        }
        
        return result.ToArray();
    }
}
