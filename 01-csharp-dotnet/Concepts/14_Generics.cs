// =====================================================================
// 14 — GENERICS
// =====================================================================
// INTERVIEW DEFINITION:
//   "Generics let you write a class or method once with a type parameter
//    T, and use it with any type while keeping full type safety. The
//    compiler checks types at compile time, there is no casting, and for
//    value types there is no boxing. List<T> and Dictionary<TKey,TValue>
//    are generic."
//
// CONSTRAINTS (where T : ...)
//   where T : class        -> reference type
//   where T : struct       -> non-nullable value type
//   where T : new()        -> has a parameterless constructor
//   where T : BaseClass    -> derives from BaseClass
//   where T : IComparable<T> -> implements an interface
//   where T : notnull      -> non-nullable
//
// VARIANCE (senior-level, know the idea)
//   out T (covariance)     : IEnumerable<string> can be used as IEnumerable<object>
//   in T  (contravariance) : Action<object> can be used as Action<string>
//
// .NET DETAIL: For value types the JIT creates specialized native code
//   per type (List<int>, List<double>); reference types share one copy.
// =====================================================================

namespace CSharpConcepts.Concepts;

public static class Generics
{
    // generic method with constraint
    static T Max<T>(IEnumerable<T> items) where T : IComparable<T>
    {
        using var e = items.GetEnumerator();
        if (!e.MoveNext()) throw new InvalidOperationException("empty");
        T best = e.Current;
        while (e.MoveNext())
            if (e.Current.CompareTo(best) > 0) best = e.Current;
        return best;
    }

    // generic class: a tiny repository like in your .NET projects
    interface IEntity { int Id { get; } }
    record Student(int Id, string Name) : IEntity;

    class InMemoryRepository<T> where T : IEntity
    {
        private readonly Dictionary<int, T> _items = new();
        public void Add(T item) => _items[item.Id] = item;
        public T? GetById(int id) => _items.TryGetValue(id, out var item) ? item : default;
        public IReadOnlyCollection<T> All() => _items.Values;
    }

    // generic result type, popular in clean-architecture projects
    record Result<T>(bool Success, T? Value, string? Error)
    {
        public static Result<T> Ok(T value) => new(true, value, null);
        public static Result<T> Fail(string error) => new(false, default, error);
    }

    public static void Run()
    {
        Console.WriteLine($"Max ints: {Max(new[] { 3, 9, 2 })}, Max strings: {Max(new[] { "a", "z", "m" })}");

        var repo = new InMemoryRepository<Student>();
        repo.Add(new Student(1, "Ammar"));
        Console.WriteLine($"repo get 1: {repo.GetById(1)}, get 2: {repo.GetById(2)?.ToString() ?? "null"}");

        var r = Result<int>.Fail("not enough balance");
        Console.WriteLine($"Result: success={r.Success}, error={r.Error}");

        IEnumerable<object> objects = new List<string> { "covariance works" };   // out T
        Console.WriteLine(objects.First());
    }

    // =================================================================
    // PRACTICE
    // 1. Write a generic Swap<T>(ref T a, ref T b).
    // 2. Write class Stack<T> yourself with Push/Pop/Peek using an array
    //    that doubles in size. What's the amortized Big-O of Push?
    // 3. Why does "Max<T>" need "where T : IComparable<T>"? Remove it and
    //    read the compiler error.
    // 4. Interview drill: "What are generics and why are they better than
    //    using object?"
    // =================================================================
}
