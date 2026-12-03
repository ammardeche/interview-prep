// =====================================================================
// 15 — COLLECTIONS AND THEIR BIG-O   (bridge between C# and DSA)
// =====================================================================
// INTERVIEW DEFINITION:
//   "I choose a collection by the operations I need most. List<T> for
//    ordered data with index access, Dictionary for key lookup in O(1),
//    HashSet for fast 'have I seen this', Queue for FIFO / BFS, Stack for
//    LIFO / DFS / matching brackets, PriorityQueue for 'always give me the
//    smallest', SortedDictionary when I need keys in order."
//
// CHEAT SHEET (average case)
//   T[] / List<T>        index O(1), Add (end) O(1)*, Insert/Remove middle O(n),
//                        Contains O(n), Sort O(n log n)          *amortized
//   LinkedList<T>        add/remove at known node O(1), find O(n)
//   Dictionary<K,V>      add / get / remove / ContainsKey O(1)
//   HashSet<T>           add / remove / Contains O(1)
//   SortedDictionary<K,V> O(log n) (red-black tree), keys sorted
//   SortedSet<T>         O(log n), Min/Max, range views
//   Queue<T>             Enqueue / Dequeue / Peek O(1)
//   Stack<T>             Push / Pop / Peek O(1)
//   PriorityQueue<E,P>   Enqueue / Dequeue O(log n), Peek O(1)  (.NET 6+, MIN-heap)
//
// INTERFACES
//   IEnumerable<T> -> can be iterated (foreach), lazy
//   ICollection<T> -> + Count, Add, Remove
//   IList<T>       -> + index access
//   IReadOnlyList<T> / IReadOnlyCollection<T> -> return these from APIs
//
// GOTCHAS
//   - dict[key] throws KeyNotFoundException if missing; use TryGetValue.
//   - Modifying a collection inside foreach -> InvalidOperationException.
//   - PriorityQueue is a MIN-heap; for max-heap use a reversed comparer.
//   - Concurrent collections (ConcurrentDictionary) for multi-threading.
// =====================================================================

namespace CSharpConcepts.Concepts;

public static class Collections
{
    public static void Run()
    {
        // Dictionary: frequency count (THE most common DSA pattern)
        var freq = new Dictionary<char, int>();
        foreach (char c in "banana")
            freq[c] = freq.GetValueOrDefault(c) + 1;
        Console.WriteLine("freq: " + string.Join(", ", freq.Select(kv => $"{kv.Key}={kv.Value}")));

        // HashSet: seen-before check
        var seen = new HashSet<int>();
        bool hasDup = new[] { 1, 2, 3, 2 }.Any(x => !seen.Add(x));
        Console.WriteLine($"has duplicate: {hasDup}");

        // Stack: LIFO
        var stack = new Stack<int>();
        stack.Push(1); stack.Push(2);
        Console.WriteLine($"stack pop: {stack.Pop()}");     // 2

        // Queue: FIFO
        var queue = new Queue<string>();
        queue.Enqueue("first"); queue.Enqueue("second");
        Console.WriteLine($"queue dequeue: {queue.Dequeue()}");   // first

        // PriorityQueue: min-heap
        var pq = new PriorityQueue<string, int>();
        pq.Enqueue("low", 5); pq.Enqueue("urgent", 1); pq.Enqueue("mid", 3);
        Console.Write("pq order: ");
        while (pq.Count > 0) Console.Write(pq.Dequeue() + " ");
        Console.WriteLine();

        // Max-heap trick
        var maxHeap = new PriorityQueue<int, int>(Comparer<int>.Create((a, b) => b.CompareTo(a)));
        foreach (var x in new[] { 3, 9, 4 }) maxHeap.Enqueue(x, x);
        Console.WriteLine($"max-heap top: {maxHeap.Peek()}");

        // SortedDictionary keeps keys ordered
        var sorted = new SortedDictionary<int, string> { [3] = "c", [1] = "a", [2] = "b" };
        Console.WriteLine("sorted keys: " + string.Join(",", sorted.Keys));

        // Modify-during-foreach trap
        var list = new List<int> { 1, 2, 3 };
        try { foreach (var x in list) if (x == 2) list.Remove(x); }
        catch (InvalidOperationException) { Console.WriteLine("can't modify list during foreach"); }
        list.RemoveAll(x => x == 2);   // correct way
    }

    // =================================================================
    // PRACTICE
    // 1. Without looking: write the Big-O of every operation in the cheat sheet.
    // 2. Solve "Two Sum" (#1) with a Dictionary<int,int> in O(n).
    // 3. Use a Stack<char> to check if "({[]})" is balanced (#20).
    // 4. Find the K most frequent numbers with Dictionary + PriorityQueue (#347).
    // 5. Interview drill: "List vs LinkedList — when would you pick each?"
    // =================================================================
}
