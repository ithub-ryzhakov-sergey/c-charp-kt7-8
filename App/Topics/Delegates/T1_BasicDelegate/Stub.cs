using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace App.Topics.Delegates.T1_BasicDelegate;

public delegate int IntUnary(int x);

public delegate bool IntPredicate(int x);

public class IntAlgorithms
{
    public static int[] Map(int[] source, IntUnary f)
    {
        if (f == null) { throw new ArgumentNullException("f"); }

        if (source == null) { throw new ArgumentNullException("source"); }
        else
        {
            int[] _source = new int[source.Length];
            for (int i = 0; i < _source.Length; i++)
            {
                _source[i] = f(source[i]);
                Console.WriteLine(_source[i]);
            }
            return _source;
        }
    }

    public static int[] Filter(int[] source, IntPredicate predicate)
    {
        if (source == null) { throw new ArgumentNullException("source"); }
        if (predicate == null) { throw new ArgumentNullException("predicate"); }
        
        List<int> _source = new List<int>();

        foreach (int element in source) 
        {
            if (predicate(element) == true)
            {
                _source.Add(element);
            }
        }
        return _source.ToArray();
    }
}
