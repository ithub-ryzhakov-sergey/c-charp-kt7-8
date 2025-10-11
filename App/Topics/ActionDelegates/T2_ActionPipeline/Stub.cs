namespace App.Topics.ActionDelegates.T2_ActionPipeline;

public class ActionPipeline 
{
    public static int InvokeAll(string input, params Action<string>[] handlers)
    {
        int count = 0;
        if (handlers == null)
        {
            throw new ArgumentNullException();
        }
        for (int i = 0; i < handlers.Length; i++ )
        {
            if (handlers[i] == null)
            {
                continue;
            }
            else
            {
                handlers[i](input);
                count++;
            }
        }
        return count;
    }
}

