namespace App.Topics.FuncDelegates.T3_FuncFilterMap;




public static class LinqLite
{
    public static IEnumerable<TResult> FilterMap<T, TResult>(
        IEnumerable<T> source,
        Func<T, bool> predicate,
        Func<T, TResult> selector)
    {
        if (source == null || predicate == null || selector == null) throw new ArgumentNullException();

        return FilterMapIterator(source, predicate, selector);

        static IEnumerable<TResult> FilterMapIterator(
            IEnumerable<T> src,
            Func<T, bool> pred,
            Func<T, TResult> sel)
        {
            foreach (var item in src)
            {
                if (pred(item))
                    yield return sel(item);
            }
        }
    }
}