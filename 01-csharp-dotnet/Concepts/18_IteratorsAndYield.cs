// =====================================================================
// 18 — IEnumerable, IEnumerator, ITERATORS, yield return
// =====================================================================
// INTERVIEW DEFINITION:
//   "IEnumerable<T> means 'you can iterate over me'. It has one method,
//    GetEnumerator(), which returns an IEnumerator<T> with MoveNext() and
//    Current. foreach is just compiler sugar over that. 'yield return'
//    lets you write an iterator method easily: the compiler turns it into
//    a state machine that produces items lazily, one at a time, only when
//    the caller asks for the next one."
//
// WHY IT MATTERS
//   - Lazy evaluation: you can represent infinite or huge sequences.
//   - It's how LINQ's deferred execution works (file 17).
//   - Memory: stream items instead of building a full List<T>.
//
// foreach (var x in items) { ... }  compiles roughly to:
//   using var e = items.GetEnumerator();
//   while (e.MoveNext()) { var x = e.Current; ... }
//
// yield break -> stop the sequence early.
// IAsyncEnumerable<T> + await foreach -> async streaming (e.g. reading DB rows).
// =====================================================================

namespace CSharpConcepts.Concepts;

public static class IteratorsAndYield
{
    static IEnumerable<int> Numbers()
    {
        Console.WriteLine("  [start]");
        yield return 1;
        Console.WriteLine("  [after 1]");
        yield return 2;
        Console.WriteLine("  [after 2]");
        yield return 3;
        Console.WriteLine("  [end]");
    }

    static IEnumerable<long> Fibonacci()   // infinite, but lazy
    {
        long a = 0, b = 1;
        while (true)
        {
            yield return a;
            (a, b) = (b, a + b);
        }
    }

    static IEnumerable<int> EvensUpTo(int max)
    {
        for (int i = 0; ; i += 2)
        {
            if (i > max) yield break;
            yield return i;
        }
    }

    public static void Run()
    {
        var seq = Numbers();             // nothing printed yet!
        Console.WriteLine("created sequence");
        foreach (var n in seq) Console.WriteLine($"  got {n}");

        Console.WriteLine("first 10 fib: " + string.Join(",", Fibonacci().Take(10)));
        Console.WriteLine("evens up to 10: " + string.Join(",", EvensUpTo(10)));

        // foreach by hand
        using var e = new List<string> { "a", "b" }.GetEnumerator();
        while (e.MoveNext()) Console.WriteLine($"  manual: {e.Current}");
    }

    // =================================================================
    // PRACTICE
    // 1. Predict the exact print order of the Numbers() demo, then run it.
    // 2. Write IEnumerable<string> ReadLinesLazy(string path) with yield.
    //    Why is it better than File.ReadAllLines for a 5 GB log file?
    // 3. Write a "Range(start, count)" iterator yourself.
    // 4. Interview drill: "What does yield return do?"
    // =================================================================
}
