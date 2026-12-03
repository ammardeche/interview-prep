# 01 — C# & .NET Concepts

A console project where every file is one interview topic:

1. **INTERVIEW block** at the top: the definition to say out loud, key points, common questions, traps
2. **Run()**: a demo showing the concept (predict the output first!)
3. **PRACTICE** at the bottom: exercises + an interview drill

```bash
cd 01-csharp-dotnet
dotnet run          # menu
dotnet run -- 3     # run topic 03
dotnet run -- all   # run everything
```
Requires the .NET 8 SDK (or newer). Topic 23 uses the `Microsoft.Extensions.DependencyInjection` NuGet package (restored automatically).

## ⚠️ Start here — weak spots
`01` value vs reference → `02` stack vs heap → `03` null / NRE → `04` GC → `05` IDisposable → `08` parameter passing

## Checklist (tick when you can explain it without looking)

| # | Topic | Read | Practice done | Can explain in English |
|---|---|---|---|---|
| 01 | Value vs reference types | ⬜ | ⬜ | ⬜ |
| 02 | Stack vs heap | ⬜ | ⬜ | ⬜ |
| 03 | Null, NRE, nullable types | ⬜ | ⬜ | ⬜ |
| 04 | Garbage collection | ⬜ | ⬜ | ⬜ |
| 05 | IDisposable / using | ⬜ | ⬜ | ⬜ |
| 06 | Boxing / unboxing | ⬜ | ⬜ | ⬜ |
| 07 | Strings & immutability | ⬜ | ⬜ | ⬜ |
| 08 | ref / out / in / params | ⬜ | ⬜ | ⬜ |
| 09 | class vs struct vs record | ⬜ | ⬜ | ⬜ |
| 10 | OOP 4 pillars | ⬜ | ⬜ | ⬜ |
| 11 | Interface vs abstract class | ⬜ | ⬜ | ⬜ |
| 12 | Modifiers, static, const/readonly | ⬜ | ⬜ | ⬜ |
| 13 | Equality & GetHashCode | ⬜ | ⬜ | ⬜ |
| 14 | Generics | ⬜ | ⬜ | ⬜ |
| 15 | Collections & Big-O | ⬜ | ⬜ | ⬜ |
| 16 | Delegates, events, lambdas | ⬜ | ⬜ | ⬜ |
| 17 | LINQ & deferred execution | ⬜ | ⬜ | ⬜ |
| 18 | IEnumerable & yield | ⬜ | ⬜ | ⬜ |
| 19 | Exception handling | ⬜ | ⬜ | ⬜ |
| 20 | async / await | ⬜ | ⬜ | ⬜ |
| 21 | Threads & concurrency | ⬜ | ⬜ | ⬜ |
| 22 | Modern C# features | ⬜ | ⬜ | ⬜ |
| 23 | Dependency injection | ⬜ | ⬜ | ⬜ |
| 24 | .NET runtime (CLR, IL, JIT) | ⬜ | ⬜ | ⬜ |

## Later (advanced, after the basics)
Span<T>/Memory<T> and performance, reflection & attributes, source generators, expression trees, unsafe code, benchmarking with BenchmarkDotNet.
