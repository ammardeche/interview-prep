// =====================================================================
// 20 — async / await AND Tasks         (asked in almost EVERY .NET interview)
// =====================================================================
// INTERVIEW DEFINITION:
//   "async/await lets us write asynchronous code that looks sequential.
//    When we await an I/O operation (database, HTTP, file), the thread is
//    NOT blocked — it goes back to the thread pool and can serve other
//    requests. When the operation finishes, the method continues. A Task
//    represents an operation that will complete in the future. In a web
//    API this gives scalability: fewer threads handle more requests."
//
// KEY IDEAS
//   - async does NOT mean 'new thread'. For I/O no thread waits at all.
//   - CPU-bound work -> Task.Run (moves it to a thread pool thread).
//   - I/O-bound work -> just await the async API (ReadAsync, SaveChangesAsync).
//   - The compiler turns an async method into a STATE MACHINE.
//   - Task.WhenAll -> run independent operations concurrently.
//   - Task.WhenAny -> first one wins (timeouts).
//   - CancellationToken -> pass it everywhere, respect it.
//
// MISTAKES INTERVIEWERS ASK ABOUT
//   1. .Result / .Wait() -> blocks a thread; can DEADLOCK in apps with a
//      SynchronizationContext (WinForms/WPF, old ASP.NET). "Sync over async".
//   2. async void -> exceptions can't be caught by the caller, crash the
//      process. Only allowed for event handlers.
//   3. Forgetting await -> fire-and-forget, exceptions lost.
//   4. Awaiting in a loop when calls are independent -> use WhenAll.
//   5. ConfigureAwait(false): in LIBRARY code, don't resume on the original
//      context. ASP.NET Core has no SynchronizationContext, so it matters less there.
//   6. ValueTask: avoid allocation when result is often available synchronously.
//
// Thread vs Task: Thread = an OS thread (expensive). Task = a unit of work,
//   scheduled on the thread pool; composable with await.
// =====================================================================

using System.Diagnostics;

namespace CSharpConcepts.Concepts;

public static class AsyncAwait
{
    static async Task<string> FetchAsync(string name, int ms, CancellationToken ct = default)
    {
        await Task.Delay(ms, ct);      // simulates I/O (DB/HTTP) — no thread blocked
        return $"{name} ({ms}ms)";
    }

    static async Task RunAsync()
    {
        var sw = Stopwatch.StartNew();
        // Sequential: ~600ms
        var a = await FetchAsync("users", 300);
        var b = await FetchAsync("payments", 300);
        Console.WriteLine($"sequential: {a}, {b} -> {sw.ElapsedMilliseconds} ms");

        sw.Restart();
        // Concurrent: ~300ms
        var t1 = FetchAsync("users", 300);
        var t2 = FetchAsync("payments", 300);
        string[] results = await Task.WhenAll(t1, t2);
        Console.WriteLine($"WhenAll:    {string.Join(", ", results)} -> {sw.ElapsedMilliseconds} ms");

        // Cancellation / timeout
        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));
        try { await FetchAsync("slow report", 1000, cts.Token); }
        catch (OperationCanceledException) { Console.WriteLine("cancelled after 100 ms"); }

        // Exceptions flow through await
        try { await FailAsync(); }
        catch (InvalidOperationException ex) { Console.WriteLine($"caught from async Task: {ex.Message}"); }

        // CPU-bound work -> Task.Run
        long sum = await Task.Run(() => { long s = 0; for (int i = 0; i < 10_000_000; i++) s += i; return s; });
        Console.WriteLine($"Task.Run CPU result: {sum}");
    }

    static async Task FailAsync()
    {
        await Task.Delay(10);
        throw new InvalidOperationException("db down");
    }

    public static void Run()
    {
        // In a console app it's OK to block at the very top (no SynchronizationContext).
        // In real code: make Main async ("static async Task Main") and await all the way.
        RunAsync().GetAwaiter().GetResult();
    }

    // =================================================================
    // PRACTICE
    // 1. Explain why "sequential" takes ~600ms and "WhenAll" ~300ms.
    // 2. Write an async void method that throws. Try to catch it from the
    //    caller. What happens? Change it to async Task.
    // 3. In your dorm API: make sure every controller -> service -> EF call
    //    is async and passes CancellationToken (HttpContext.RequestAborted).
    // 4. Interview drill: "Does async/await create a new thread?"
    //    "What is the difference between Task.Run and async/await?"
    // =================================================================
}
