// =====================================================================
// 05 — IDisposable, using, FINALIZERS
// =====================================================================
// INTERVIEW DEFINITION:
//   "IDisposable is the pattern for releasing unmanaged resources (files,
//    sockets, DB connections, OS handles) deterministically. The GC only
//    frees memory and runs at unknown times, so we call Dispose() as soon
//    as we're done. The 'using' statement guarantees Dispose() is called,
//    even if an exception is thrown, because it compiles to try/finally."
//
// SYNTAX
//   using (var f = File.OpenRead(path)) { ... }   // classic block
//   using var f = File.OpenRead(path);            // C# 8 declaration: disposed at end of scope
//   await using var conn = ...;                   // IAsyncDisposable
//
// Dispose vs Finalizer
//   Dispose()   : called by YOU (or using), deterministic, fast.
//   Finalizer   : ~MyClass(), called by GC thread at unknown time,
//                 last-chance safety net for unmanaged handles. Slow.
//   GC.SuppressFinalize(this) in Dispose -> skip the finalizer.
//
// RULES
//   - If your class OWNS a disposable field, your class should be
//     IDisposable too.
//   - Dispose should be safe to call many times (idempotent).
//   - In ASP.NET Core, the DI container disposes services it created.
//   - Don't dispose something you didn't create (e.g. injected HttpClient).
//   - HttpClient: don't new it per request (socket exhaustion) — use
//     IHttpClientFactory.
// =====================================================================

namespace CSharpConcepts.Concepts;

public static class DisposableAndUsing
{
    sealed class FakeConnection : IDisposable
    {
        private readonly string _name;
        private bool _disposed;

        public FakeConnection(string name)
        {
            _name = name;
            Console.WriteLine($"  [{_name}] opened");
        }

        public void Query()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            Console.WriteLine($"  [{_name}] query ok");
        }

        public void Dispose()
        {
            if (_disposed) return;          // idempotent
            _disposed = true;
            Console.WriteLine($"  [{_name}] disposed");
        }
    }

    public static void Run()
    {
        Console.WriteLine("using block:");
        using (var c = new FakeConnection("A"))
        {
            c.Query();
        }   // Dispose called here

        Console.WriteLine("using declaration + exception:");
        try
        {
            using var c2 = new FakeConnection("B");
            c2.Query();
            throw new InvalidOperationException("something failed");
        }   // Dispose STILL called before catch runs
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"  caught: {ex.Message}");
        }

        Console.WriteLine("use after dispose:");
        var c3 = new FakeConnection("C");
        c3.Dispose();
        try { c3.Query(); }
        catch (ObjectDisposedException) { Console.WriteLine("  ObjectDisposedException"); }
    }

    // =================================================================
    // PRACTICE
    // 1. Rewrite the "using block" by hand as try/finally. That's what the
    //    compiler generates — be able to write it on a whiteboard.
    // 2. Create class ReportWriter that owns a StreamWriter field. Make it
    //    IDisposable correctly.
    // 3. Why is "new HttpClient()" inside a loop/request a bug? What do you
    //    use in ASP.NET Core instead?
    // 4. Interview drill: "Difference between Dispose and Finalize?"
    // =================================================================
}
