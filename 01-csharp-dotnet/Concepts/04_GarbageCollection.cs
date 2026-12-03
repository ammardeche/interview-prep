// =====================================================================
// 04 — GARBAGE COLLECTION (GC)                    (YOUR WEAK SPOT)
// =====================================================================
// INTERVIEW DEFINITION:
//   "The .NET Garbage Collector automatically frees heap memory used by
//    objects that are no longer reachable. It starts from 'roots' (static
//    fields, local variables on thread stacks, CPU registers, GC handles),
//    marks every object it can reach, and reclaims the rest. It is
//    generational: new objects go into Gen 0, survivors are promoted to
//    Gen 1 and Gen 2, because most objects die young."
//
// HOW IT WORKS (3 phases)
//   1. MARK    : walk from roots, mark reachable objects.
//   2. SWEEP   : unreachable objects are garbage.
//   3. COMPACT : move live objects together to remove gaps, update refs.
//
// GENERATIONS
//   Gen 0  -> new short-lived objects. Collected very often, very fast.
//   Gen 1  -> buffer between short and long lived.
//   Gen 2  -> long-lived objects (caches, singletons). Full GC = expensive.
//   LOH    -> Large Object Heap: objects >= 85,000 bytes (big arrays).
//             Collected with Gen 2, not compacted by default.
//   POH    -> Pinned Object Heap (.NET 5+), for pinned buffers.
//
// IMPORTANT FACTS
//   - GC is NON-deterministic: you don't know WHEN an object is freed.
//   - GC manages MEMORY only. Files, sockets, DB connections are
//     unmanaged resources -> you must release them with Dispose (file 05).
//   - Finalizers (~ClassName) run on a separate thread later; objects
//     with a finalizer survive one extra GC. Avoid them unless you wrap
//     raw unmanaged handles (and then prefer SafeHandle).
//   - GC.Collect() in production code is almost always a mistake.
//   - Workstation GC (desktop) vs Server GC (ASP.NET, one heap per core).
//
// "CAN YOU HAVE A MEMORY LEAK IN .NET?"  -> YES. Answer with examples:
//   - Event handlers not unsubscribed (publisher keeps subscriber alive)
//   - Static collections / caches that only grow
//   - Timers not disposed, long-lived closures capturing big objects
//   - Not disposing unmanaged resources (handles, connections)
// =====================================================================

namespace CSharpConcepts.Concepts;

public static class GarbageCollection
{
    static readonly List<byte[]> LeakyCache = new();   // static root -> never collected

    public static void Run()
    {
        var obj = new object();
        Console.WriteLine($"new object generation: {GC.GetGeneration(obj)}");   // 0

        GC.Collect();   // ONLY for demo purposes
        Console.WriteLine($"after 1 GC: {GC.GetGeneration(obj)}");              // 1
        GC.Collect();
        Console.WriteLine($"after 2 GCs: {GC.GetGeneration(obj)}");             // 2

        var big = new byte[100_000];   // >= 85,000 bytes -> LOH
        Console.WriteLine($"big array generation (LOH reports as 2): {GC.GetGeneration(big)}");

        // WeakReference: lets us observe if an object got collected
        var weak = CreateUnreachable();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        Console.WriteLine($"unreachable object still alive? {weak.IsAlive}");   // usually False

        // Leak demo: objects in a static list stay reachable forever
        for (int i = 0; i < 10; i++) LeakyCache.Add(new byte[1024 * 1024]);
        Console.WriteLine($"managed memory now ~{GC.GetTotalMemory(false) / (1024 * 1024)} MB (cache keeps 10 MB alive)");
        LeakyCache.Clear();   // remove the root -> now collectable
        GC.Collect();
        Console.WriteLine($"after clearing cache ~{GC.GetTotalMemory(true) / (1024 * 1024)} MB");

        Console.WriteLine($"collections so far: gen0={GC.CollectionCount(0)}, gen1={GC.CollectionCount(1)}, gen2={GC.CollectionCount(2)}");
    }

    static WeakReference CreateUnreachable() => new(new object());

    // =================================================================
    // PRACTICE
    // 1. Explain in English: why are generations a good idea? (hint:
    //    "most objects die young" = generational hypothesis)
    // 2. Write a Publisher class with "public event Action? Tick;" and a
    //    Subscriber that subscribes in its constructor. Show how the
    //    publisher keeps the subscriber alive. Fix it with unsubscribe.
    // 3. What is the difference between Dispose() and a finalizer?
    //    (answer is in file 05 — try first without looking)
    // 4. Interview drill: "Can you have a memory leak in C#?" Give 3
    //    concrete examples in under 90 seconds.
    // =================================================================
}
