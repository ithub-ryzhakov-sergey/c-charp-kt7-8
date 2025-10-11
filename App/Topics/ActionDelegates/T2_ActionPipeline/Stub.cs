namespace App.Topics.ActionDelegates.T2_ActionPipeline
{
    public static class ActionPipeline
    {
        public static int InvokeAll(string input, params Action<string>[] handlers)
        {
            if (handlers == null)
            {
                throw new ArgumentNullException(nameof(handlers));
            }

            int count = 0;

            foreach (var handler in handlers)
            {
                if (handler == null)
                {
                    continue;
                }
                handler(input);
                count++;
            }

            return count;
        }
    }
}