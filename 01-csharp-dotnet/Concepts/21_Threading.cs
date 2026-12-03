// =====================================================================
// 21 — THREADS, RACE CONDITIONS, LOCKS, CONCURRENCY
// =====================================================================
// INTERVIEW DEFINITION:
//   "A race condition happens when several threads read and write shared
//    data at the same time and the result depends on timing. counter++ is
//    not atomic: it is read, add, write. We protect shared state with
//    'lock' (only one thread enters the critical section), with Interlocked
//    for simple atomic operations, or we avoid shared mutable state by using
//    concurrent collections or immutable data."
//
// TOOLS
//   lock (obj) { }           -> Monitor; simple mutual exclusion. Lock on a
//                               private readonly object, never on 'this' or a string.
//   Interlocked.Increment    -> atomic ++ without a lock
//   SemaphoreSlim            -> limit concurrency (e.g. max 3 calls at once);
//                               has WaitAsync -> usable with async code
//   ConcurrentDictionary     -> thread-safe dictionary (GetOrAdd, AddOrUpdate)
//   ConcurrentQueue, Channel<T> -> producer/consumer
//   Parallel.For / ForEach   -> CPU-bound data parallelism
//   volatile                 -> visibility, NOT atomicity (rarely needed)
//
// DEADLOCK: two threads each hold a lock the other needs.
//   Prevent: always take locks in the same order; keep lock scope small;
//   never "await" inside a lock (compiler forbids it — use SemaphoreSlim).
//
// PROCESS vs THREAD: a process has its own memory; threads in a process
//   share the heap but each has its own stack.
// =====================================================================

using System.Collections.Concurrent;

namespace CSharpConcepts.Concepts;

public static class Threading
{
    private static readonly object Sync = new();

    public static void Run()
    {
        const int threads = 8, perThread = 100_000;

        int unsafeCounter = 0;
        Parallel.For(0, threads, _ => { for (int i = 0; i < perThread; i++) unsafeCounter++; });
        Console.WriteLine($"no lock:     {unsafeCounter} (expected {threads * perThread}) <- race condition");

        int lockedCounter = 0;
        Parallel.For(0, threads, _ =>
        {
            for (int i = 0; i < perThread; i++)
                lock (Sync) { lockedCounter++; }
        });
        Console.WriteLine($"lock:        {lockedCounter}");

        int atomicCounter = 0;
        Parallel.For(0, threads, _ => { for (int i = 0; i < perThread; i++) Interlocked.Increment(ref atomicCounter); });
        Console.WriteLine($"Interlocked: {atomicCounter}");

        var wordCounts = new ConcurrentDictionary<string, int>();
        var words = Enumerable.Repeat(new[] { "net", "angular", "net" }, 1000).SelectMany(x => x).ToArray();
        Parallel.ForEach(words, w => wordCounts.AddOrUpdate(w, 1, (_, old) => old + 1));
        Console.WriteLine($"ConcurrentDictionary: net={wordCounts["net"]}, angular={wordCounts["angular"]}");

        // SemaphoreSlim: max 2 at a time
        var gate = new SemaphoreSlim(2);
        int maxSeen = 0, current = 0;
        var tasks = Enumerable.Range(0, 6).Select(async _ =>
        {
            await gate.WaitAsync();
            try
            {
                int now = Interlocked.Increment(ref current);
                InterlockedMax(ref maxSeen, now);
                await Task.Delay(50);
                Interlocked.Decrement(ref current);
            }
            finally { gate.Release(); }
        });
        Task.WhenAll(tasks).GetAwaiter().GetResult();
        Console.WriteLine($"SemaphoreSlim(2): max concurrent = {maxSeen}");
    }

    static void InterlockedMax(ref int target, int value)
    {
        int initial;
        do
        {
            initial = target;
            if (value <= initial) return;
        } while (Interlocked.CompareExchange(ref target, value, initial) != initial);
    }

    // =================================================================
    // PRACTICE
    // 1. Run it several times. Why does the "no lock" number change?
    // 2. Write two methods that lock A then B, and B then A, on two threads.
    //    Reproduce a deadlock, then fix it by ordering the locks.
    // 3. Why is a Singleton service with a normal Dictionary field dangerous
    //    in ASP.NET Core? Fix it.
    // 4. Interview drill: "What is a race condition and how do you prevent it?"
    // =================================================================
}
