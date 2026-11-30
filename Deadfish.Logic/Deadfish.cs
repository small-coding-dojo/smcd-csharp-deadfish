namespace Deadfish.Logic;

public class Deadfish
{
    public static int[] Parse(string input)
    {
        var commandStack = new Stack<char>(input);

        var value = 0;
        while (commandStack.Any())
        {
            var character = commandStack.Pop();
            if(character == 'i')
            {
                value ++;
            }
        }

        return [ value ];
    }
}
