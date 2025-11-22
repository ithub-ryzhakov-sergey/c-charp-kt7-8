namespace App.Topics.Delegates.T1_BasicDelegate;


public delegate int IntUnary(int x);
public delegate bool IntPredicate(int x);









public class IntAlgorithms
{
    






    public static int[] Map(int[] source, IntUnary f)
    {
        if( source == null || f == null )
        {
            throw new ArgumentNullException("с# сам предложил скобки это не гпт");
        }

        int[] mapped = new int[source.Length];

        for( int i = 0; i < source.Length; i++ )
        {
            mapped[i] =f(source[i]);
        }

        return mapped;
    }







    public static int[] Filter(int[] source, IntPredicate predicate)
    {
        if (source == null || predicate == null)
        {
            throw new ArgumentNullException("с# сам предложил скобки это не гпт");
        }



        var result = new List<int>();

        for (int i = 0; i < source.Length; i++)
        {
            if (predicate(source[i]))
                result.Add(source[i]);
        }

        return result.ToArray();





    }
}