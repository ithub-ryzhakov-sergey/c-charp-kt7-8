namespace App.Topics.Delegates.T1_BasicDelegate;

public delegate int IntUnary(int x);
public delegate bool IntPredicate(int x);

public class IntAlgorithms
{
    public static int[] Map(int[] source, IntUnary f)
    {
        if (source == null) throw new ArgumentNullException(nameof(source));
        if (f == null) throw new ArgumentNullException(nameof(f));
        int[] result = new int[source.Length];
        for (int i = 0; i < source.Length; i++)
        {
            result[i] = f(source[i]);
        }
        return result;
    }
    public static int[] Filter(int[] source, IntPredicate predicate)
    {
        if (source == null) throw new ArgumentNullException(nameof(source));
        if (predicate == null) throw new ArgumentNullException(nameof(predicate));
        if (source.Length == 0) return new int[0];

        int count = 0;
        for (int i = 0; i < source.Length; i++)
        {
            if (predicate(source[i]))
                count++;
        }

        int[] result = new int[count];
        int idx = 0;
        for (int i = 0; i < source.Length; i++)
        {
            if (predicate(source[i]))
            {
                result[idx++] = source[i];
            }
        }
        return result;
    }
}

