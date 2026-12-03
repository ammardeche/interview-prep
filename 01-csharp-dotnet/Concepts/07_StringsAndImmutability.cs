// =====================================================================
// 07 — STRINGS, IMMUTABILITY, StringBuilder
// =====================================================================
// INTERVIEW DEFINITION:
//   "string in C# is an immutable reference type. Every 'modification'
//    (+, Replace, ToUpper) creates a NEW string. That makes strings
//    thread-safe and safe as dictionary keys, but concatenating in a loop
//    is O(n^2) because each step copies everything. For building strings
//    in loops we use StringBuilder, which uses a resizable buffer."
//
// KEY POINTS
//   - == on strings compares CONTENT (operator is overloaded).
//   - String literals are INTERNED: identical literals share one object.
//   - Comparison: use string.Equals(a, b, StringComparison.OrdinalIgnoreCase)
//     instead of a.ToLower() == b.ToLower() (allocations + culture bugs).
//   - string.IsNullOrEmpty / IsNullOrWhiteSpace for validation.
//   - Interpolation $"..." is the modern way to format.
//   - DSA tip: strings are immutable, so to modify characters convert
//     to char[] (s.ToCharArray()), work, then new string(arr).
//   - s[i] is O(1); s.Substring is O(k) (it copies).
//   - ReadOnlySpan<char> lets you slice WITHOUT copying.
// =====================================================================

using System.Diagnostics;
using System.Text;

namespace CSharpConcepts.Concepts;

public static class StringsAndImmutability
{
    public static void Run()
    {
        string a = "hello";
        string b = a.ToUpper();         // new string
        Console.WriteLine($"a={a}, b={b}");

        string lit1 = "dotnet";
        string lit2 = "dotnet";
        string built = new string("dotnet".ToCharArray());
        Console.WriteLine($"lit1 == built: {lit1 == built}");                       // True (content)
        Console.WriteLine($"same object (literals): {ReferenceEquals(lit1, lit2)}"); // True (interned)
        Console.WriteLine($"same object (built):    {ReferenceEquals(lit1, built)}");// False

        Console.WriteLine($"ignore case equal: {string.Equals("Kielce", "KIELCE", StringComparison.OrdinalIgnoreCase)}");

        const int n = 20_000;
        var sw = Stopwatch.StartNew();
        string s = "";
        for (int i = 0; i < n; i++) s += "x";           // O(n^2)
        long slow = sw.ElapsedMilliseconds;

        sw.Restart();
        var sb = new StringBuilder();
        for (int i = 0; i < n; i++) sb.Append('x');     // O(n) amortized
        string fast = sb.ToString();
        Console.WriteLine($"+= : {slow} ms   StringBuilder: {sw.ElapsedMilliseconds} ms   (n={n})");

        // DSA pattern: modify characters
        char[] chars = "racecar".ToCharArray();
        Array.Reverse(chars);
        Console.WriteLine($"reversed: {new string(chars)}");

        // Span slicing: no copy
        ReadOnlySpan<char> span = "2026-12-03".AsSpan();
        Console.WriteLine($"year via span: {span[..4].ToString()}");
    }

    // =================================================================
    // PRACTICE
    // 1. Write bool IsPalindrome(string s) WITHOUT creating a new string
    //    (two pointers — you'll meet this again in DSA topic 4).
    // 2. Write string Compress("aaabcc") -> "a3b1c2" with StringBuilder.
    //    What's the Big-O with and without StringBuilder?
    // 3. Why are immutable strings safe to share between threads?
    // 4. Interview drill: "Why is string immutable in .NET?"
    // =================================================================
}
