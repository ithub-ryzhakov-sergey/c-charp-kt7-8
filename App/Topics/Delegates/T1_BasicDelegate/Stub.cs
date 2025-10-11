using System;

namespace App.Topics.Delegates.T1_BasicDelegate
{
    public delegate int IntUnary(int x);
    public delegate bool IntPredicate(int x);

    public static class IntAlgorithms
    {
        public static int[] Map(int[] source, IntUnary f)
        {
            
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            if (f == null)
                throw new ArgumentNullException(nameof(f));

            
            if (source.Length == 0)
                return new int[0];

           
            int[] result = new int[source.Length];
            for (int i = 0; i < source.Length; i++)
            {
                result[i] = f(source[i]);
            }

            return result;
        }

        public static int[] Filter(int[] source, IntPredicate predicate)
        {
            
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            if (predicate == null)
                throw new ArgumentNullException(nameof(predicate));

            
            if (source.Length == 0)
                return new int[0];

           
            var tempList = new System.Collections.Generic.List<int>();

            
            for (int i = 0; i < source.Length; i++)
            {
                if (predicate(source[i]))
                {
                    tempList.Add(source[i]);
                }
            }

            
            return tempList.ToArray();
        }
    }
}
