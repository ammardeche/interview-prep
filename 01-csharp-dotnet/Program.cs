// =====================================================================
// HOW TO USE
//   cd 01-csharp-dotnet
//   dotnet run            -> shows the menu
//   dotnet run -- 3       -> runs topic 03 (Null handling)
//   dotnet run -- all     -> runs every topic
//
// STUDY LOOP FOR EACH FILE
//   1. Read the INTERVIEW block at the top. Close the file and say the
//      definition out loud in English (30-60 seconds).
//   2. Predict what Run() prints BEFORE you run it. Then run it.
//   3. Do the PRACTICE tasks at the bottom of the file.
//   4. Tick the topic in README.md.
// =====================================================================

using CSharpConcepts.Concepts;

var topics = new (string Name, Action Run)[]
{
    ("Value types vs reference types",        ValueVsReferenceTypes.Run),
    ("Stack vs heap (memory model)",          StackVsHeap.Run),
    ("Null, NullReferenceException, nullable", NullHandling.Run),
    ("Garbage collection",                    GarbageCollection.Run),
    ("IDisposable and using",                 DisposableAndUsing.Run),
    ("Boxing and unboxing",                   BoxingUnboxing.Run),
    ("Strings and immutability",              StringsAndImmutability.Run),
    ("Parameter passing: ref / out / in",     ParameterPassing.Run),
    ("class vs struct vs record",             ClassStructRecord.Run),
    ("OOP: the 4 pillars",                    OopPillars.Run),
    ("Interface vs abstract class",           InterfacesVsAbstractClasses.Run),
    ("Access modifiers, static, const/readonly", ModifiersAndStatic.Run),
    ("Equality and GetHashCode",              EqualityAndHashCode.Run),
    ("Generics",                              Generics.Run),
    ("Collections and their Big-O",           Collections.Run),
    ("Delegates, events, lambdas",            DelegatesEventsLambdas.Run),
    ("LINQ and deferred execution",           Linq.Run),
    ("IEnumerable, iterators, yield",         IteratorsAndYield.Run),
    ("Exception handling",                    ExceptionHandling.Run),
    ("async / await and Tasks",               AsyncAwait.Run),
    ("Threads, locks, concurrency",           Threading.Run),
    ("Modern C# (pattern matching, extensions...)", ModernCSharp.Run),
    ("Dependency injection and lifetimes",    DependencyInjection.Run),
    ("The .NET runtime: CLR, IL, JIT",        DotnetRuntime.Run),
};

void RunTopic(int i)
{
    Console.WriteLine();
    Console.WriteLine($"===== {i + 1:00}. {topics[i].Name} =====");
    topics[i].Run();
}

if (args.Length > 0 && args[0] == "all")
{
    for (int i = 0; i < topics.Length; i++) RunTopic(i);
    return;
}

if (args.Length > 0 && int.TryParse(args[0], out int n) && n >= 1 && n <= topics.Length)
{
    RunTopic(n - 1);
    return;
}

Console.WriteLine("C# / .NET interview concepts. Run: dotnet run -- <number>");
for (int i = 0; i < topics.Length; i++)
    Console.WriteLine($"  {i + 1,2}. {topics[i].Name}");
