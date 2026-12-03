// =====================================================================
// 09 — class vs struct vs record
// =====================================================================
// INTERVIEW DEFINITION:
//   "A class is a reference type with identity: two objects with the same
//    data are still different objects. A struct is a value type, copied
//    on assignment, best for small immutable data like a Point or Money.
//    A record (C# 9) is a type designed for data: it gets value-based
//    equality, a readable ToString, and non-destructive mutation with
//    'with'. 'record' is a class; 'record struct' is a struct."
//
// COMPARISON
//                    class        struct          record (class)
//   kind             reference    value           reference
//   equality (==)    reference    (no == by default) by VALUE
//   inheritance      yes          no              yes (records only)
//   null             yes          no (unless T?)  yes
//   typical use      services,    small values    DTOs, events,
//                    entities     (<=16 bytes)    value objects
//
// WHEN TO USE A STRUCT (Microsoft guideline)
//   small (~16 bytes), immutable, short-lived, logically a single value,
//   not boxed often.
//
// RECORD FEATURES
//   record Person(string Name, int Age);   // positional: props + ctor + Deconstruct
//   var older = p with { Age = 30 };       // copy with changes
//   Equals / GetHashCode / ToString generated
// =====================================================================

namespace CSharpConcepts.Concepts;

public static class ClassStructRecord
{
    class PersonClass
    {
        public string Name { get; init; } = "";
        public int Age { get; init; }
    }

    readonly struct Money
    {
        public decimal Amount { get; }
        public string Currency { get; }
        public Money(decimal amount, string currency) { Amount = amount; Currency = currency; }
        public override string ToString() => $"{Amount} {Currency}";
    }

    record PersonRecord(string Name, int Age);

    public static void Run()
    {
        var c1 = new PersonClass { Name = "Ammar", Age = 22 };
        var c2 = new PersonClass { Name = "Ammar", Age = 22 };
        Console.WriteLine($"class  equal? {c1 == c2}   Equals? {c1.Equals(c2)}");  // False False

        var r1 = new PersonRecord("Ammar", 22);
        var r2 = new PersonRecord("Ammar", 22);
        Console.WriteLine($"record equal? {r1 == r2}   ToString: {r1}");          // True

        var r3 = r1 with { Age = 23 };
        Console.WriteLine($"with-expression: {r3}, original unchanged: {r1}");

        var (name, age) = r1;   // deconstruction
        Console.WriteLine($"deconstructed: {name}, {age}");

        var m1 = new Money(10, "PLN");
        var m2 = m1;            // copy
        Console.WriteLine($"struct: {m1} / {m2}, Equals: {m1.Equals(m2)}");     // value equality via ValueType.Equals (reflection — slow!)
    }

    // =================================================================
    // PRACTICE
    // 1. Turn Money into "readonly record struct Money(decimal Amount, string Currency)".
    //    What do you get for free?
    // 2. In your dorm-payment-system: which types should be records
    //    (DTOs / requests / responses) and which classes (entities)? Why
    //    shouldn't EF Core entities be records?
    // 3. Interview drill: "When would you choose a struct over a class?"
    // =================================================================
}
