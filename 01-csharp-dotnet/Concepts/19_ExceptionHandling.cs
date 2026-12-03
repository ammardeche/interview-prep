// =====================================================================
// 19 — EXCEPTION HANDLING
// =====================================================================
// INTERVIEW DEFINITION:
//   "Exceptions signal that something unexpected happened that the current
//    code cannot handle. We catch an exception only where we can do
//    something useful (retry, return a proper error, log with context).
//    'finally' always runs, for cleanup. We catch specific exceptions,
//    not the base Exception, except at the top level (global handler/
//    middleware) where we log and return a 500."
//
// RULES A SENIOR EXPECTS
//   - Catch specific -> general order (most specific first).
//   - "throw;" re-throws and KEEPS the stack trace.
//     "throw ex;" RESETS the stack trace (bad).
//   - Wrap with context: throw new PaymentException("...", ex) (inner exception).
//   - Don't use exceptions for normal control flow (use TryParse / Result<T>).
//   - Never swallow: catch { } with nothing inside hides bugs.
//   - Exception filters: catch (HttpRequestException ex) when (ex.StatusCode == 404)
//   - In ASP.NET Core: global exception middleware / IExceptionHandler
//     + ProblemDetails responses.
//
// COMMON BUILT-IN EXCEPTIONS
//   ArgumentException / ArgumentNullException / ArgumentOutOfRangeException
//   InvalidOperationException (object in wrong state)
//   NullReferenceException (a bug, never throw it yourself)
//   KeyNotFoundException, IndexOutOfRangeException, FormatException
//   NotImplementedException, NotSupportedException
//   OperationCanceledException (cancellation tokens)
// =====================================================================

namespace CSharpConcepts.Concepts;

public static class ExceptionHandling
{
    class InsufficientFundsException(decimal missing)
        : Exception($"Missing {missing} PLN")
    {
        public decimal Missing { get; } = missing;
    }

    static void Withdraw(decimal balance, decimal amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "must be positive");
        if (amount > balance) throw new InsufficientFundsException(amount - balance);
    }

    public static void Run()
    {
        foreach (var amount in new[] { -5m, 500m, 50m })
        {
            try
            {
                Withdraw(100, amount);
                Console.WriteLine($"  withdrew {amount}");
            }
            catch (InsufficientFundsException ex)             // specific first
            {
                Console.WriteLine($"  business error: {ex.Message}");
            }
            catch (ArgumentException ex)                      // ArgumentOutOfRange derives from it
            {
                Console.WriteLine($"  bad input: {ex.ParamName}");
            }
            finally
            {
                Console.WriteLine("  finally: always runs");
            }
        }

        // throw; vs throw ex;
        try { Rethrow(); }
        catch (Exception ex) { Console.WriteLine($"stack trace kept, origin: {ex.StackTrace?.Split('\n')[0].Trim()}"); }

        // Exception filter
        try { throw new InvalidOperationException("code=42"); }
        catch (InvalidOperationException ex) when (ex.Message.Contains("42"))
        {
            Console.WriteLine("filter matched code=42");
        }

        // Prefer TryParse over try/catch for expected failures
        Console.WriteLine($"int.TryParse(\"abc\") -> {int.TryParse("abc", out _)}");
    }

    static void Rethrow()
    {
        try { Inner(); }
        catch (Exception)
        {
            // log here...
            throw;          // keeps original stack trace (points to Inner)
        }
    }

    static void Inner() => throw new InvalidOperationException("from Inner");

    // =================================================================
    // PRACTICE
    // 1. Change "throw;" to "throw ex;" (catch (Exception ex)). Compare the
    //    first line of the stack trace. Explain the difference.
    // 2. Add a global exception handler to your dorm-payment-system API
    //    that returns ProblemDetails (RFC 7807) with the right status code.
    // 3. Return Result<T> instead of throwing for "insufficient funds".
    //    When is an exception better, and when is Result<T> better?
    // 4. Interview drill: "How do you handle errors in a .NET Web API?"
    // =================================================================
}
