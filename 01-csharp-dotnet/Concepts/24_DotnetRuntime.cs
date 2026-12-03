// =====================================================================
// 24 — THE .NET RUNTIME: CLR, IL, JIT, CTS, ASSEMBLIES
// =====================================================================
// INTERVIEW DEFINITION:
//   "C# code is compiled by Roslyn into IL (Intermediate Language) inside
//    an assembly (.dll). At runtime, the CLR (Common Language Runtime)
//    loads the assembly and the JIT compiler converts IL into native
//    machine code for the current CPU, method by method, the first time
//    each method runs. The CLR also provides garbage collection, type
//    safety, exception handling and security."
//
// TERMS
//   CLR   : the runtime engine (in .NET 5+ the runtime is called CoreCLR).
//   IL/CIL/MSIL : CPU-independent bytecode inside .dll files.
//   JIT   : Just-In-Time compiler: IL -> native code at runtime.
//           Tiered compilation: fast quick-JIT first, optimized re-JIT for hot methods.
//   AOT   : Ahead-Of-Time (Native AOT): compile to native before running ->
//           fast startup, smaller memory, no JIT, but some limits (reflection).
//   CTS   : Common Type System — types shared by all .NET languages.
//   CLS   : Common Language Specification — rules for cross-language code.
//   BCL   : Base Class Library (System.*, collections, IO...).
//   Assembly : compiled unit (.dll/.exe) with IL + metadata + manifest.
//   NuGet : package manager.
//   Managed code : runs under the CLR (GC etc.). Unmanaged: C/C++, OS handles.
//
// .NET FRAMEWORK vs .NET (Core)
//   .NET Framework 4.8 : Windows only, legacy, maintenance mode.
//   .NET 5/6/7/8/9/10  : cross-platform (Windows, Linux, macOS), open source,
//                        faster. EVEN versions are LTS (long-term support):
//                        .NET 8 (Nov 2023) and .NET 10 (Nov 2025).
//   .NET Standard : old API contract to share libraries between both.
//
// SDK vs RUNTIME: the SDK builds apps (dotnet build); the runtime only runs them.
// =====================================================================

using System.Reflection;
using System.Runtime.InteropServices;

namespace CSharpConcepts.Concepts;

public static class DotnetRuntime
{
    public static void Run()
    {
        Console.WriteLine($"runtime:   {RuntimeInformation.FrameworkDescription}");
        Console.WriteLine($"OS:        {RuntimeInformation.OSDescription}");
        Console.WriteLine($"CPU arch:  {RuntimeInformation.ProcessArchitecture}");
        Console.WriteLine($"Server GC: {System.Runtime.GCSettings.IsServerGC}");

        var asm = Assembly.GetExecutingAssembly();
        Console.WriteLine($"assembly:  {asm.GetName().Name} v{asm.GetName().Version}");

        // Reflection reads METADATA stored in the assembly next to the IL
        int typeCount = asm.GetTypes().Length;
        Console.WriteLine($"types in this assembly (incl. compiler-generated): {typeCount}");

        // You can see the IL size of a method — it exists before JIT
        var method = typeof(DotnetRuntime).GetMethod(nameof(Run))!;
        Console.WriteLine($"IL bytes of Run(): {method.GetMethodBody()?.GetILAsByteArray()?.Length}");
    }

    // =================================================================
    // PRACTICE
    // 1. Draw the pipeline: .cs -> (Roslyn) -> IL in .dll -> (CLR + JIT) -> native.
    // 2. Install "ILSpy" or use sharplab.io: look at the IL and the lowered C#
    //    for an async method and a 'using' statement. You'll SEE the state
    //    machine (file 20) and try/finally (file 05).
    // 3. Publish a small app with Native AOT: dotnet publish -p:PublishAot=true
    //    Compare startup time and file size.
    // 4. Interview drill: "What happens when you run a C# program?"
    // =================================================================
}
