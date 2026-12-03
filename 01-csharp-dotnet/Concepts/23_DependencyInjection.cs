// =====================================================================
// 23 — DEPENDENCY INJECTION AND SERVICE LIFETIMES   (core ASP.NET Core topic)
// =====================================================================
// INTERVIEW DEFINITION:
//   "Dependency Injection means a class receives its dependencies from
//    outside (usually through the constructor) instead of creating them
//    with 'new'. The class depends on an interface, and the DI container
//    decides which implementation to give. This gives loose coupling,
//    easy testing with mocks, and central configuration. It is how we
//    apply the Dependency Inversion Principle."
//
// LIFETIMES (memorize — asked constantly)
//   Transient : NEW instance every time it's requested.
//               Lightweight, stateless services.
//   Scoped    : ONE instance per scope = per HTTP request in ASP.NET Core.
//               DbContext is scoped.
//   Singleton : ONE instance for the whole app lifetime.
//               Caches, configuration. MUST be thread-safe.
//
// CAPTIVE DEPENDENCY (classic senior question)
//   A Singleton that depends on a Scoped service "captures" it forever
//   -> e.g. one DbContext shared across all requests = bugs.
//   ASP.NET Core throws in Development (ValidateScopes). Fix: inject
//   IServiceScopeFactory and create a scope, or change lifetimes.
//   Rule: a service may only depend on services with EQUAL or LONGER lifetime.
//
// OTHER
//   - Constructor injection is preferred (dependencies are explicit).
//   - Service Locator (asking the container inside your code) is an anti-pattern.
//   - Too many constructor parameters = class does too much (SRP smell).
// =====================================================================

using Microsoft.Extensions.DependencyInjection;

namespace CSharpConcepts.Concepts;

public static class DependencyInjection
{
    interface IIdService { Guid Id { get; } }
    class IdService : IIdService { public Guid Id { get; } = Guid.NewGuid(); }

    interface ITransientId : IIdService { }
    interface IScopedId : IIdService { }
    interface ISingletonId : IIdService { }
    class TransientId : IdService, ITransientId { }
    class ScopedId : IdService, IScopedId { }
    class SingletonId : IdService, ISingletonId { }

    interface IPaymentGateway { string Charge(decimal amount); }
    class FakeGateway : IPaymentGateway { public string Charge(decimal amount) => $"charged {amount}"; }

    // Constructor injection with a primary constructor (C# 12)
    class PaymentService(IPaymentGateway gateway)
    {
        public string PayRent(decimal amount) => gateway.Charge(amount);
    }

    class BadSingleton(IScopedId scoped) { public Guid Captured => scoped.Id; }

    public static void Run()
    {
        var services = new ServiceCollection();
        services.AddTransient<ITransientId, TransientId>();
        services.AddScoped<IScopedId, ScopedId>();
        services.AddSingleton<ISingletonId, SingletonId>();
        services.AddScoped<IPaymentGateway, FakeGateway>();
        services.AddScoped<PaymentService>();
        services.AddSingleton<BadSingleton>();

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });

        for (int request = 1; request <= 2; request++)
        {
            using var scope = provider.CreateScope();      // = one HTTP request
            var sp = scope.ServiceProvider;
            string Short(IIdService s) => s.Id.ToString()[..4];

            Console.WriteLine($"request {request}: " +
                $"transient {Short(sp.GetRequiredService<ITransientId>())}/{Short(sp.GetRequiredService<ITransientId>())}  " +
                $"scoped {Short(sp.GetRequiredService<IScopedId>())}/{Short(sp.GetRequiredService<IScopedId>())}  " +
                $"singleton {Short(sp.GetRequiredService<ISingletonId>())}");

            Console.WriteLine($"  {sp.GetRequiredService<PaymentService>().PayRent(650)}");
        }

        try
        {
            provider.GetRequiredService<BadSingleton>();
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine("captive dependency detected: singleton cannot consume scoped service");
        }
    }

    // =================================================================
    // PRACTICE
    // 1. Predict which IDs repeat (same within a request? across requests?).
    // 2. Write a unit test idea: how would you test PaymentService without a
    //    real payment provider? (Fake/mock IPaymentGateway.)
    // 3. In your dorm API Program.cs: list every registration and say why it
    //    has that lifetime. Is DbContext scoped? Any singleton using it?
    // 4. Interview drill: "Explain Transient vs Scoped vs Singleton with examples."
    // =================================================================
}
