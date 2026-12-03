// =====================================================================
// 03 — NULL, NullReferenceException, NULLABLE TYPES   (YOUR WEAK SPOT)
// =====================================================================
// INTERVIEW DEFINITION:
//   "null means a reference variable does not point to any object.
//    A NullReferenceException is thrown when you try to use a member
//    (field, property, method) through a reference that is null. You
//    prevent it by validating inputs, using null-conditional (?.) and
//    null-coalescing (??) operators, and by enabling Nullable Reference
//    Types so the compiler warns you before runtime."
//
// TWO DIFFERENT FEATURES — don't confuse them:
//   1. Nullable VALUE types: int?  ==  Nullable<int>
//      A real struct with HasValue and Value. Lets an int be "no value".
//   2. Nullable REFERENCE types (C# 8+, <Nullable>enable</Nullable>):
//      string  = "should never be null"  (compiler warns if you assign null)
//      string? = "may be null"           (compiler warns if you use it unchecked)
//      This is ONLY compile-time analysis. Nothing changes at runtime.
//
// OPERATORS YOU MUST KNOW
//   a?.B        -> null if a is null, else a.B
//   a ?? b      -> a if not null, else b
//   a ??= b     -> assign b only if a is null
//   a!          -> "null-forgiving": tells compiler "trust me". Use rarely.
//   x is null / x is not null  -> safest null check (can't be overloaded)
//   ArgumentNullException.ThrowIfNull(arg)  -> guard clause (.NET 6+)
//
// WHERE NREs COME FROM IN REAL PROJECTS
//   - Uninitialized fields / properties (List never created)
//   - FirstOrDefault() returned null and you used it
//   - Dictionary lookup patterns, JSON deserialization missing fields
//   - EF Core navigation property not loaded (no Include)
//   - DI service not registered / constructor parameter null
//
// HOW TO DEBUG ONE (say this in interviews):
//   "I read the stack trace to find the exact line, check which reference
//    on that line can be null, then find WHY it is null (not loaded, not
//    initialized, bad input). The fix is at the source, not just a ?."
// =====================================================================

namespace CSharpConcepts.Concepts;

public static class NullHandling
{
    class Customer
    {
        public string Name { get; set; } = "";
        public Address? Address { get; set; }        // may be null
        public List<string> Tags { get; } = new();   // initialized -> never null
    }

    class Address { public string City { get; set; } = ""; }

    public static void Run()
    {
        var c = new Customer { Name = "Ammar" };

        // 1) Classic NRE
        try
        {
            Console.WriteLine(c.Address.City.Length);  // Address is null -> boom
        }
        catch (NullReferenceException ex)
        {
            Console.WriteLine($"NRE caught: {ex.Message}");
        }

        // 2) Safe navigation + fallback
        string city = c.Address?.City ?? "unknown";
        Console.WriteLine($"city = {city}");

        // 3) ??= lazy init
        c.Address ??= new Address { City = "Kielce" };
        Console.WriteLine($"city after ??= : {c.Address.City}");

        // 4) Nullable value type
        int? maybeAge = null;
        Console.WriteLine($"HasValue={maybeAge.HasValue}, GetValueOrDefault={maybeAge.GetValueOrDefault()}");
        maybeAge = 22;
        if (maybeAge is int age) Console.WriteLine($"age = {age}");

        // 5) FirstOrDefault trap
        var names = new List<string> { "Ana", "Bob" };
        string? found = names.FirstOrDefault(n => n.StartsWith("Z"));
        Console.WriteLine(found is null ? "not found (null), handled safely" : found);

        // 6) Guard clause
        try { Greet(null); }
        catch (ArgumentNullException ex) { Console.WriteLine($"Guard: {ex.ParamName} was null"); }
    }

    static void Greet(string? name)
    {
        ArgumentNullException.ThrowIfNull(name);
        Console.WriteLine($"Hello {name}");
    }

    // =================================================================
    // PRACTICE
    // 1. Write string GetCityUpper(Customer? c) that never throws and
    //    returns "N/A" when anything in the chain is null. One line.
    // 2. Remove "= new()" from Tags and call c.Tags.Add("x"). Read the
    //    compiler warning, then the runtime exception. Fix it two ways.
    // 3. Explain: why is "c.Address!.City" dangerous?
    // 4. Find one place in your dorm-payment-system where a null could
    //    reach a service (e.g. FirstOrDefault from EF). Add a guard and a
    //    proper 404 / domain error instead of an NRE.
    // 5. Interview drill: "What is the difference between int? and string?"
    // =================================================================
}
