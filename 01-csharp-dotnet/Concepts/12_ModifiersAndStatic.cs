// =====================================================================
// 12 — ACCESS MODIFIERS, static, const vs readonly, sealed
// =====================================================================
// ACCESS MODIFIERS (from most to least open)
//   public             -> anyone
//   protected internal -> same assembly OR derived classes
//   internal           -> same assembly (project) only  [default for top-level types]
//   protected          -> this class + derived classes
//   private protected  -> derived classes in the same assembly
//   private            -> this class only                [default for members]
//
// static
//   "A static member belongs to the TYPE, not to an instance. There is one
//    copy shared by everyone. A static class cannot be instantiated and
//    holds only static members (e.g. Math, extension method classes)."
//   - Static constructor runs once, before first use, thread-safe.
//   - Static state is global state: hard to test, and a classic source of
//     memory leaks and thread-safety bugs.
//
// const vs readonly  (VERY common question)
//   const    : compile-time constant, implicitly static, only primitives
//              and string. Value is COPIED into other assemblies that use
//              it -> changing it requires recompiling them.
//   readonly : set at declaration or in the constructor, runtime value,
//              any type. For reference types only the REFERENCE is fixed:
//              readonly List<int> can still be .Add()-ed to!
//   static readonly : one runtime-constant value per type.
//
// sealed : class can't be inherited (also enables small JIT optimizations).
// =====================================================================

namespace CSharpConcepts.Concepts;

public static class ModifiersAndStatic
{
    class Counter
    {
        public static int InstancesCreated;          // shared by all
        public int Id { get; }                       // per instance

        static Counter() => Console.WriteLine("  static ctor runs once");
        public Counter() => Id = ++InstancesCreated;
    }

    class Config
    {
        public const int MaxRetries = 3;                         // compile-time
        public static readonly DateTime StartedAt = DateTime.Now; // runtime, once
        public readonly List<string> Hosts = new();              // reference fixed, content not

        public readonly string Env;
        public Config(string env) => Env = env;                  // readonly set in ctor
    }

    public static void Run()
    {
        var a = new Counter();
        var b = new Counter();
        Console.WriteLine($"a.Id={a.Id}, b.Id={b.Id}, total={Counter.InstancesCreated}");

        var cfg = new Config("prod");
        cfg.Hosts.Add("api.example.com");         // allowed!
        // cfg.Hosts = new();                     // compile error: readonly reference
        // cfg.Env = "dev";                       // compile error
        Console.WriteLine($"MaxRetries={Config.MaxRetries}, env={cfg.Env}, hosts={cfg.Hosts.Count}");
    }

    // =================================================================
    // PRACTICE
    // 1. Make Hosts truly immutable from outside (hint: IReadOnlyList<string>
    //    property over a private list, or ImmutableArray).
    // 2. Why is a static mutable List<T> dangerous in an ASP.NET Core app
    //    that handles many requests in parallel?
    // 3. Interview drill: "const vs readonly vs static readonly?"
    // =================================================================
}
