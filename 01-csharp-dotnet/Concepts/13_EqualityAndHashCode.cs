// =====================================================================
// 13 — EQUALITY: ==, Equals, ReferenceEquals, GetHashCode
// =====================================================================
// INTERVIEW DEFINITION:
//   "For classes, == and Equals compare REFERENCES by default (same object?).
//    For structs, Equals compares field values. You can override Equals
//    to get value equality, and then you MUST override GetHashCode too,
//    because Dictionary and HashSet first use the hash code to find the
//    bucket, then Equals to confirm. Records do all of this for you."
//
// THE HASH CODE CONTRACT
//   1. If a.Equals(b) is true -> a.GetHashCode() == b.GetHashCode().
//   2. Equal hash codes do NOT mean equal objects (collisions are OK).
//   3. Hash code must not change while the object is inside a HashSet /
//      used as a Dictionary key -> use immutable fields for it.
//   Breaking rule 1 = Dictionary "can't find" keys you just added.
//
// TOOLS
//   ReferenceEquals(a, b)       -> always reference comparison
//   IEquatable<T>               -> typed Equals, no boxing for structs
//   HashCode.Combine(a, b, c)   -> easy correct GetHashCode
//   IEqualityComparer<T>        -> custom equality for a Dictionary/HashSet
//
// DSA LINK: Dictionary/HashSet are O(1) average ONLY because of good hash
//   codes. All keys with the same hash -> O(n) per lookup.
// =====================================================================

namespace CSharpConcepts.Concepts;

public static class EqualityAndHashCode
{
    class PointNoEquals { public int X, Y; }

    sealed class Point : IEquatable<Point>
    {
        public int X { get; }
        public int Y { get; }
        public Point(int x, int y) { X = x; Y = y; }

        public bool Equals(Point? other) => other is not null && X == other.X && Y == other.Y;
        public override bool Equals(object? obj) => Equals(obj as Point);
        public override int GetHashCode() => HashCode.Combine(X, Y);
        public static bool operator ==(Point? a, Point? b) => a?.Equals(b) ?? b is null;
        public static bool operator !=(Point? a, Point? b) => !(a == b);
    }

    public static void Run()
    {
        var n1 = new PointNoEquals { X = 1, Y = 2 };
        var n2 = new PointNoEquals { X = 1, Y = 2 };
        Console.WriteLine($"default class: == {n1 == n2}, Equals {n1.Equals(n2)}");   // False False

        var p1 = new Point(1, 2);
        var p2 = new Point(1, 2);
        Console.WriteLine($"overridden:    == {p1 == p2}, Equals {p1.Equals(p2)}, same object {ReferenceEquals(p1, p2)}");

        var setBad = new HashSet<PointNoEquals> { n1 };
        var setGood = new HashSet<Point> { p1 };
        Console.WriteLine($"HashSet contains equal copy? no-equals: {setBad.Contains(n2)}, with-equals: {setGood.Contains(p2)}");

        // Custom comparer: case-insensitive dictionary keys
        var dict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase) { ["Ammar"] = 1 };
        Console.WriteLine($"dict[\"AMMAR\"] = {dict["AMMAR"]}");
    }

    // =================================================================
    // PRACTICE
    // 1. Override Equals in a class but NOT GetHashCode. Add to a HashSet
    //    and call Contains with an equal copy. Explain the result.
    // 2. Rewrite Point as a record. How many lines did you delete?
    // 3. DSA: for "Group Anagrams" (#49) you need a key for a group of
    //    words. Why is a sorted string a good Dictionary key but a char[]
    //    is not?
    // 4. Interview drill: "Why must you override GetHashCode with Equals?"
    // =================================================================
}
