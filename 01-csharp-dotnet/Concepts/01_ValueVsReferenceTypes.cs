// =====================================================================
// 01 — VALUE TYPES vs REFERENCE TYPES            (YOUR WEAK SPOT — START HERE)
// =====================================================================
// INTERVIEW DEFINITION (say it like this):
//   "A value type variable holds the data itself. A reference type
//    variable holds a reference (an address) that points to an object
//    on the managed heap. When you assign or pass a value type, the data
//    is copied. When you assign or pass a reference type, only the
//    reference is copied, so both variables point to the SAME object."
//
// VALUE TYPES:     int, long, double, decimal, bool, char, enum, struct,
//                  DateTime, Guid, (int, string) tuples, Nullable<T> (int?)
// REFERENCE TYPES: class, interface, delegate, record (class), string,
//                  arrays (even int[]), object, dynamic
//
// OBJECT vs REFERENCE (people mix these up):
//   var p = new Person();
//     - "new Person()" creates the OBJECT on the heap.
//     - "p" is a VARIABLE that stores a REFERENCE to that object.
//     - p2 = p copies the reference -> 2 references, 1 object.
//
// COMMON QUESTIONS
//   Q: Is string a value type?  A: No, it is a reference type, but it is
//      IMMUTABLE and == is overloaded to compare text, so it FEELS like one.
//   Q: Are value types always on the stack?  A: No! See file 02.
//   Q: Default values?  A: value types -> 0 / false / all fields zeroed;
//      reference types -> null.
//   Q: Can a value type be null?  A: Only with Nullable<T> (int?).
//
// TRAPS
//   - Changing a struct that you got from a List<T> changes a COPY.
//   - Passing an object to a method lets the method MODIFY the object,
//     but NOT replace the caller's variable (unless you use ref). File 08.
// =====================================================================

namespace CSharpConcepts.Concepts;

public static class ValueVsReferenceTypes
{
    struct PointStruct { public int X; }
    class PointClass { public int X; }

    public static void Run()
    {
        // ---- value type: copy of the data
        var s1 = new PointStruct { X = 1 };
        var s2 = s1;          // full copy
        s2.X = 99;
        Console.WriteLine($"struct: s1.X={s1.X}, s2.X={s2.X}");   // 1, 99

        // ---- reference type: copy of the reference
        var c1 = new PointClass { X = 1 };
        var c2 = c1;          // same object, two references
        c2.X = 99;
        Console.WriteLine($"class:  c1.X={c1.X}, c2.X={c2.X}");   // 99, 99
        Console.WriteLine($"same object? {ReferenceEquals(c1, c2)}"); // True

        // ---- arrays are reference types, even if they hold ints
        int[] a = { 1, 2, 3 };
        int[] b = a;
        b[0] = 100;
        Console.WriteLine($"array a[0]={a[0]}");                   // 100

        // ---- string: reference type but immutable
        string t1 = "hi";
        string t2 = t1;
        t2 += "!";            // creates a NEW string, t1 untouched
        Console.WriteLine($"string t1={t1}, t2={t2}");            // hi, hi!

        // ---- the List<struct> trap
        var list = new List<PointStruct> { new() { X = 1 } };
        var item = list[0];   // indexer returns a COPY
        item.X = 50;
        Console.WriteLine($"list[0].X after editing copy = {list[0].X}"); // 1
        // list[0].X = 50;    // compile error CS1612: cannot modify a copy
    }

    // =================================================================
    // PRACTICE
    // 1. Predict the output of Run() line by line, then run: dotnet run -- 1
    // 2. Write a method void Reset(PointClass p) { p = new PointClass(); }
    //    Call it. Does the caller's object change? Explain WHY in English.
    // 3. Write void Bump(PointClass p) { p.X++; } — does the caller see it?
    // 4. Make PointStruct a "readonly struct". What stops compiling? Why is
    //    an immutable struct the recommended design?
    // 5. Interview drill: explain the difference between "object",
    //    "reference" and "variable" in under 45 seconds.
    // =================================================================
}
