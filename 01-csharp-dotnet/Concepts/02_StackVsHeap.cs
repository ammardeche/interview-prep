// =====================================================================
// 02 — STACK vs HEAP (THE .NET MEMORY MODEL)     (YOUR WEAK SPOT)
// =====================================================================
// INTERVIEW DEFINITION:
//   "The stack is a small, fast, per-thread memory area. Each method call
//    pushes a frame with its local variables and parameters, and the frame
//    is removed automatically when the method returns. The managed heap is
//    a shared memory area where objects created with 'new' (reference
//    types) live. The heap is cleaned up by the Garbage Collector, not by
//    returning from a method."
//
// THE IMPORTANT NUANCE (seniors love this question):
//   "Value types live on the stack" is a SIMPLIFICATION. The real rule:
//   A value lives WHERE ITS CONTAINER LIVES.
//     - local int in a method              -> stack
//     - int field inside a class object    -> heap (inside that object)
//     - int inside an int[] array          -> heap (arrays are objects)
//     - boxed int (object o = 5)           -> heap
//     - local captured by a lambda         -> heap (in a closure object)
//     - local in an async method / iterator-> heap (in the state machine)
//   A reference type object is ALWAYS on the heap; the REFERENCE to it
//   can be on the stack (local variable) or on the heap (a field).
//
// KEY FACTS
//   - Each thread has its own stack (default ~1 MB). Heap is shared.
//   - Too-deep recursion -> StackOverflowException (cannot be caught!).
//   - Stack allocation/free is almost free (move a pointer).
//   - Heap allocation is cheap in .NET, but creates GC work later.
//   - Span<T> / stackalloc let you use stack memory for performance.
//
// COMMON QUESTIONS
//   Q: Why is too much allocation bad?   A: More GC pauses (file 04).
//   Q: What causes StackOverflowException? A: Infinite/deep recursion.
//      Fix: iterative version with an explicit Stack<T> (useful in DSA!).
// =====================================================================

namespace CSharpConcepts.Concepts;

public static class StackVsHeap
{
    class Holder { public int Number; }   // Number lives on the HEAP

    public static void Run()
    {
        int local = 10;                    // stack (local in this frame)
        var holder = new Holder();         // object on heap, reference 'holder' on stack
        holder.Number = 20;                // int stored inside heap object
        int[] arr = { 1, 2, 3 };           // ints stored on heap (array object)

        Console.WriteLine($"local={local}, holder.Number={holder.Number}, arr[0]={arr[0]}");

        // Closure: 'counter' is a local, but the lambda captures it, so the
        // compiler moves it into a hidden heap object.
        int counter = 0;
        Action inc = () => counter++;
        inc(); inc();
        Console.WriteLine($"captured counter = {counter}");   // 2

        // Deep recursion uses stack frames. Iteration does not.
        Console.WriteLine($"SumRecursive(1000) = {SumRecursive(1000)}");
        Console.WriteLine($"SumIterative(1_000_000) = {SumIterative(1_000_000)}");
        // SumRecursive(10_000_000) would likely crash with StackOverflowException.

        // stackalloc: memory on the stack, no GC involved
        Span<int> buffer = stackalloc int[4];
        buffer[0] = 42;
        Console.WriteLine($"stackalloc buffer[0] = {buffer[0]}");
    }

    static long SumRecursive(int n) => n == 0 ? 0 : n + SumRecursive(n - 1);

    static long SumIterative(int n)
    {
        long sum = 0;
        for (int i = 1; i <= n; i++) sum += i;
        return sum;
    }

    // =================================================================
    // PRACTICE
    // 1. For every variable in Run(), write a comment: stack or heap? Why?
    // 2. Draw (on paper) the stack and heap after line "holder.Number = 20".
    // 3. Rewrite a recursive DFS later (topic 10) using an explicit Stack<T>
    //    and explain why that avoids StackOverflowException.
    // 4. Interview drill: answer "Are value types stored on the stack?"
    //    with the nuance, in under 60 seconds.
    // =================================================================
}
