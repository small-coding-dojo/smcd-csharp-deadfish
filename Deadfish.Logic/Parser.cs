namespace Deadfish.Logic;

public class Parser
{
    private int value;
    private List<int> result = new ();

    public int[] Parse(string input)
    {
        var commandStack = new Stack<char>(input.Reverse());

        while (commandStack.Any())
        {
            var operation = (Operation) commandStack.Pop();
            value = Execute(operation);
        }
        
        return result.ToArray();
    }

    private int Execute(Operation operation)
      => operation switch
            {
               Operation.Increment => Increment(),
               Operation.Decrement => Decrement(),
               Operation.Square => Square(),
               Operation.Output =>  Output(),
               _ => value
            };

    private int Increment() => value + 1;
    private int Decrement() => value - 1;
    private int Square() => value * value;
    private int Output()
    {
        result.Add(value);
        return value;
    }
}