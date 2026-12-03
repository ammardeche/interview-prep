// =====================================================================
// 22 — MODERN C#: pattern matching, switch expressions, extension methods,
//      tuples, init / required, primary constructors, collection expressions
// =====================================================================
// WHY: Interviewers notice when you write modern, clean C#. Know WHAT each
// feature is and the C# version roughly (C# 12 = .NET 8, C# 13 = .NET 9,
// C# 14 = .NET 10).
//
// EXTENSION METHODS
//   "A static method in a static class whose first parameter has 'this'.
//    It lets you add methods to a type you don't own, without inheritance.
//    LINQ is built from extension methods on IEnumerable<T>."
//
// PATTERN MATCHING
//   type pattern     : if (shape is Circle c)
//   property pattern : if (order is { Status: "Paid", Total: > 100 })
//   relational       : x is > 0 and < 10
//   list pattern     : arr is [1, .., var last]           (C# 11)
//   switch expression: var fee = method switch { "card" => 1.5m, _ => 0m };
//
// OTHER FEATURES
//   tuples                 : (int min, int max) GetRange()  + deconstruction
//   init / required        : immutable-after-construction / must be set
//   primary constructors   : class Service(IRepo repo) { ... }   (C# 12)
//   collection expressions : int[] a = [1, 2, 3];  List<int> l = [..a, 4]; (C# 12)
//   file-scoped namespaces, global usings, top-level statements, raw strings """..."""
// =====================================================================

namespace CSharpConcepts.Concepts;

public static class StringExtensions
{
    public static bool IsPalindrome(this string s)
    {
        int l = 0, r = s.Length - 1;
        while (l < r) if (s[l++] != s[r--]) return false;
        return true;
    }

    public static string Truncate(this string s, int max) => s.Length <= max ? s : s[..max] + "...";
}

public static class ModernCSharp
{
    record Order(string Status, decimal Total, string Method);

    class Customer
    {
        public required string Email { get; init; }    // must be set, can't change later
        public string? Phone { get; init; }
    }

    static (int Min, int Max) MinMax(int[] nums) => (nums.Min(), nums.Max());

    static decimal Fee(Order o) => o switch
    {
        { Status: "Cancelled" } => 0m,
        { Method: "card", Total: > 1000 } => o.Total * 0.01m,
        { Method: "card" } => 2m,
        { Method: "blik" } => 0.5m,
        _ => 1m,
    };

    static string Classify(int x) => x switch
    {
        < 0 => "negative",
        0 => "zero",
        > 0 and < 10 => "small",
        _ => "big",
    };

    static string DescribeArray(int[] a) => a switch
    {
        [] => "empty",
        [var only] => $"one item: {only}",
        [var first, .., var last] => $"first={first}, last={last}",
    };

    public static void Run()
    {
        Console.WriteLine($"extension: \"level\".IsPalindrome() = {"level".IsPalindrome()}");
        Console.WriteLine($"extension: Truncate = {"Kielce University of Technology".Truncate(10)}");

        Console.WriteLine($"fee card 2000: {Fee(new("Paid", 2000, "card"))}, blik: {Fee(new("Paid", 50, "blik"))}");
        Console.WriteLine($"classify: {Classify(-3)}, {Classify(5)}, {Classify(50)}");
        Console.WriteLine($"list pattern: {DescribeArray([])} | {DescribeArray([7])} | {DescribeArray([1, 2, 3])}");

        var (min, max) = MinMax([4, 1, 9]);
        Console.WriteLine($"tuple: min={min}, max={max}");

        var c = new Customer { Email = "ammar@example.com" };
        // var bad = new Customer();          // compile error: Email is required
        // c.Email = "x";                     // compile error: init-only
        Console.WriteLine($"required/init: {c.Email}");

        int[] a = [1, 2];
        List<int> combined = [.. a, 3, 4];
        Console.WriteLine($"collection expression: {string.Join(",", combined)}");

        object o = 42;
        if (o is int n and > 40) Console.WriteLine($"type + relational pattern: {n}");
    }

    // =================================================================
    // PRACTICE
    // 1. Write an extension method int WordCount(this string s).
    // 2. Rewrite an if/else chain from one of your projects as a switch
    //    expression with property patterns.
    // 3. Use a primary constructor for a service class that takes an
    //    IRepository (see file 23).
    // 4. Interview drill: "What is an extension method? How does LINQ use them?"
    // =================================================================
}
