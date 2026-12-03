// =====================================================================
// 08 — PARAMETER PASSING: by value, ref, out, in, params
// =====================================================================
// INTERVIEW DEFINITION:
//   "By default C# passes EVERYTHING by value — for reference types the
//    value that gets copied is the reference. So a method can change the
//    object's data, but cannot make the caller's variable point to a new
//    object. 'ref' passes the variable itself, so the method can replace
//    it. 'out' is like ref but the method MUST assign it (TryParse
//    pattern). 'in' passes by reference but read-only (for big structs)."
//
// THE 4 CASES TO MEMORIZE
//   value type,     no ref -> method gets a copy. Caller unchanged.
//   value type,     ref    -> method changes caller's variable.
//   reference type, no ref -> method can MUTATE the object,
//                             but reassigning the parameter doesn't affect caller.
//   reference type, ref    -> method can mutate AND replace caller's object.
//
// MORE
//   out    : must be assigned inside method; caller doesn't need to init.
//   in     : readonly reference; avoids copying large structs.
//   params : variable number of arguments: Sum(1,2,3).
//   Named / optional args: Create(name: "x", retries: 3)
// =====================================================================

namespace CSharpConcepts.Concepts;

public static class ParameterPassing
{
    class Box { public int Value; }

    static void ChangeInt(int x) => x = 100;
    static void ChangeIntRef(ref int x) => x = 100;

    static void MutateBox(Box b) => b.Value = 100;            // affects caller's object
    static void ReplaceBox(Box b) => b = new Box { Value = 999 };          // caller unaffected
    static void ReplaceBoxRef(ref Box b) => b = new Box { Value = 999 };   // caller affected

    static bool TryDivide(int a, int b, out int result)
    {
        if (b == 0) { result = 0; return false; }
        result = a / b;
        return true;
    }

    static int Sum(params int[] nums) => nums.Sum();

    public static void Run()
    {
        int n = 1;
        ChangeInt(n);        Console.WriteLine($"ChangeInt      -> {n}");     // 1
        ChangeIntRef(ref n); Console.WriteLine($"ChangeIntRef   -> {n}");     // 100

        var box = new Box { Value = 1 };
        MutateBox(box);      Console.WriteLine($"MutateBox      -> {box.Value}"); // 100
        ReplaceBox(box);     Console.WriteLine($"ReplaceBox     -> {box.Value}"); // 100 (unchanged!)
        ReplaceBoxRef(ref box); Console.WriteLine($"ReplaceBoxRef  -> {box.Value}"); // 999

        if (TryDivide(10, 2, out int r)) Console.WriteLine($"TryDivide ok   -> {r}");
        if (!TryDivide(1, 0, out _))     Console.WriteLine("TryDivide by zero -> false");

        Console.WriteLine($"Sum(params)    -> {Sum(1, 2, 3, 4)}");

        // Same pattern you'll use in DSA:
        var dict = new Dictionary<string, int> { ["a"] = 1 };
        if (dict.TryGetValue("a", out int v)) Console.WriteLine($"TryGetValue    -> {v}");
    }

    // =================================================================
    // PRACTICE
    // 1. Predict all 8 outputs before running: dotnet run -- 8
    // 2. Write void Swap(ref int a, ref int b). Then a generic Swap<T>.
    // 3. Write bool TryParseAge(string s, out int age) that also rejects
    //    negative numbers and > 150.
    // 4. Interview drill: "Is C# pass-by-reference for objects?"
    //    (Correct answer: no — the REFERENCE is passed by value.)
    // =================================================================
}
