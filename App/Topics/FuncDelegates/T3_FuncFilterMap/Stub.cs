namespace App.Topics.FuncDelegates.T3_FuncFilterMap;

public class LinqLite
{
    public static IEnumerable<TResult> FilterMap<T, TResult>(IEnumerable<T> source, Func<T, bool> predicate, Func<T, TResult> selector)
    {
        if (source == null) throw new ArgumentNullException("source");
        if (predicate == null) throw new ArgumentNullException("predicate");
        if (selector == null) throw new ArgumentNullException("selector");
        foreach (var element in source)
        {
            if (predicate(element) == true)
                yield return selector(element);
        }
    }

}