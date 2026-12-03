// =====================================================================
// 17 — LINQ AND DEFERRED EXECUTION
// =====================================================================
// INTERVIEW DEFINITION:
//   "LINQ is a set of extension methods (Where, Select, OrderBy, GroupBy...)
//    to query any collection in a declarative way. Most LINQ operators use
//    DEFERRED execution: the query runs only when you enumerate it
//    (foreach, ToList, Count, First). On IEnumerable<T> LINQ runs in memory
//    with delegates; on IQueryable<T> (EF Core) it builds an expression
//    tree that is translated to SQL and runs in the database."
//
// DEFERRED vs IMMEDIATE
//   deferred  : Where, Select, OrderBy, Skip, Take, GroupBy
//   immediate : ToList, ToArray, ToDictionary, Count, Sum, First, Any, Max
//
// IEnumerable vs IQueryable (EF Core — VERY common in .NET interviews)
//   db.Users.Where(u => u.Age > 18).ToList()         -> WHERE in SQL ✅
//   db.Users.AsEnumerable().Where(u => u.Age > 18)   -> loads ALL users, filters in C# ❌
//
// TRAPS
//   - Multiple enumeration: a deferred query runs again every time.
//   - First() throws if empty, FirstOrDefault() returns default/null.
//   - Single() throws if 0 or >1 items.
//   - N+1 queries in EF: loading related data in a loop. Use Include / projection.
//   - LINQ is readable but has overhead; in DSA hot loops, plain loops are fine.
// =====================================================================

namespace CSharpConcepts.Concepts;

public static class Linq
{
    record Payment(string Student, decimal Amount, string Month);

    public static void Run()
    {
        var payments = new List<Payment>
        {
            new("Ammar", 600, "Oct"), new("Ramzi", 600, "Oct"),
            new("Ammar", 650, "Nov"), new("Yacine", 300, "Nov"),
        };

        var total = payments.Sum(p => p.Amount);
        var byStudent = payments
            .GroupBy(p => p.Student)
            .Select(g => new { Student = g.Key, Paid = g.Sum(p => p.Amount) })
            .OrderByDescending(x => x.Paid);
        Console.WriteLine($"total={total}");
        foreach (var s in byStudent) Console.WriteLine($"  {s.Student}: {s.Paid}");

        // DEFERRED EXECUTION demo
        int evaluations = 0;
        var query = payments.Where(p => { evaluations++; return p.Amount > 500; });
        Console.WriteLine($"after defining query, evaluations={evaluations}");   // 0
        _ = query.Count();
        _ = query.Count();
        Console.WriteLine($"after 2x Count(), evaluations={evaluations}");       // 8 (ran twice!)
        var cached = query.ToList();                                             // materialize once

        // Query changes if the source changes before enumeration
        var numbers = new List<int> { 1, 2, 3 };
        var big = numbers.Where(n => n > 1);
        numbers.Add(10);
        Console.WriteLine($"deferred sees new item: {string.Join(",", big)}");   // 2,3,10

        Console.WriteLine($"FirstOrDefault on empty: {payments.FirstOrDefault(p => p.Amount > 9999)?.ToString() ?? "null"}");
        Console.WriteLine($"Any > 600: {payments.Any(p => p.Amount > 600)}");
        Console.WriteLine($"Distinct months: {string.Join(",", payments.Select(p => p.Month).Distinct())}");
        Console.WriteLine($"ToDictionary: {payments.DistinctBy(p => p.Student).ToDictionary(p => p.Student, p => p.Month).Count} students");
    }

    // =================================================================
    // PRACTICE
    // 1. Write the same "byStudent" result with a plain foreach + Dictionary.
    //    Which is easier to read? Which would you use in an interview DSA problem?
    // 2. Explain why evaluations=8 and not 4.
    // 3. In your dorm project: find one EF query and check it's IQueryable
    //    until the final ToListAsync(). Is there any N+1 problem?
    // 4. Interview drill: "IEnumerable vs IQueryable?"
    // =================================================================
}
