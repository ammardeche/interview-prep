// =====================================================================
// 06 — BOXING and UNBOXING
// =====================================================================
// INTERVIEW DEFINITION:
//   "Boxing is converting a value type to 'object' (or to an interface it
//    implements). The runtime allocates a new object on the heap and
//    copies the value into it. Unboxing is the explicit cast back, which
//    checks the type and copies the value out. Boxing costs a heap
//    allocation and GC pressure, so we avoid it in hot code — mainly by
//    using generics."
//
// WHEN BOXING HAPPENS (often hidden)
//   object o = 42;                     // explicit
//   ArrayList / Hashtable (old, non-generic collections)
//   string.Format("{0}", 42) on old APIs, params object[]
//   Calling an interface method on a struct through the interface:
//       IComparable c = 5;
//   Struct used as 'object' in Equals(object) without IEquatable<T>
//
// RULES
//   - Unboxing must use the EXACT type: (int)o works, (long)o throws
//     InvalidCastException even though int fits in long.
//   - The boxed copy is independent from the original value.
//   - Generics (List<int>, Dictionary<int,int>) avoid boxing.
// =====================================================================

namespace CSharpConcepts.Concepts;

public static class BoxingUnboxing
{
    public static void Run()
    {
        int x = 10;
        object boxed = x;        // BOX: new heap object containing 10
        x = 20;
        Console.WriteLine($"x={x}, boxed={boxed}");     // 20, 10 (independent copy)

        int back = (int)boxed;   // UNBOX
        Console.WriteLine($"unboxed = {back}");

        try
        {
            long wrong = (long)boxed;   // must unbox to exact type
        }
        catch (InvalidCastException)
        {
            Console.WriteLine("InvalidCastException: unbox int as long");
        }
        long ok = (long)(int)boxed;     // unbox to int, then convert
        Console.WriteLine($"correct way: {ok}");

        // Old collection boxes every int; generic List<int> does not.
        var old = new System.Collections.ArrayList();
        old.Add(1);                     // boxing
        var modern = new List<int> { 1 }; // no boxing
        Console.WriteLine($"ArrayList[0] type: {old[0]!.GetType().Name}, List<int> count: {modern.Count}");
    }

    // =================================================================
    // PRACTICE
    // 1. Mark every line in Run() that allocates on the heap.
    // 2. Write a struct Money that implements IEquatable<Money>. Explain why
    //    this avoids boxing when used as a Dictionary key.
    // 3. Interview drill: "What is boxing and why should you care?"
    // =================================================================
}
