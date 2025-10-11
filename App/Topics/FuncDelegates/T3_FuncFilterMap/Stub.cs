namespace App.Topics.FuncDelegates.T3_FuncFilterMap;

public class LinqLite
{
    public static IEnumerable<TResult> FilterMap<T, TResult>(IEnumerable<T> source, Func<T, bool> predicate, Func<T, TResult> selector)
    {
        if (source == null || selector == null || predicate == null) throw new ArgumentNullException();

        foreach (var item in source)
        {
            if (predicate(item))
            {
                yield return selector(item);
            }
        }
    }
}