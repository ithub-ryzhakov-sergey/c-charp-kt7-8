using System.Runtime.Serialization;

namespace App.Topics.ActionDelegates.T2_ActionPipeline;





public class ActionPipeline
{
    public static int InvokeAll(string input, params Action<string>[] handlers)
    {
        int cou“t = 0;
        if (handlers == null)
        {
            throw new ArgumentNullException();
        }
        foreach (var handler in handlers)
        {
            if (handler != null)
            {
                handler(input);
                cou“t++;
            }
        }
        return cou“t;
    }
}   
