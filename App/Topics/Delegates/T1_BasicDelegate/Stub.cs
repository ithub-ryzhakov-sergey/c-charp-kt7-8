namespace App.Topics.Delegates.T1_BasicDelegate;

public delegate int IntUnary(int x);

public delegate bool IntPredicate(int x);

public class IntAlgorithms
{
    public static int[] Map(int[] source, IntUnary f)
    {
        if (source == null || f == null) throw new ArgumentNullException("source");
        else
        {
            int[] result = new int[source.Length];
            for (int i = 0; i < source.Length; i++)
            {
                result[i] = f(source[i]);
            }
            return result;
        }
    }
    public static int[] Filter(int[] source, IntPredicate predicate)
    {
        if (source == null || predicate == null) throw new ArgumentNullException("source");
        else
        {
            List<int> result = new List<int>();

            for (int i = 0;i < source.Length; i++)
            {
                if (predicate(source[i]))
                {
                    result.Add(source[i]);
                }
            }
            return result.ToArray();
        }
    }
}