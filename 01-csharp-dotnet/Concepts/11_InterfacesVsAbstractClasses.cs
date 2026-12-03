// =====================================================================
// 11 — INTERFACE vs ABSTRACT CLASS
// =====================================================================
// INTERVIEW DEFINITION:
//   "An interface is a contract: it says WHAT a type can do. A class can
//    implement many interfaces. An abstract class is a partially built
//    base class: it can hold state (fields), constructors and shared
//    code, but a class can inherit only ONE class. I use interfaces for
//    capabilities and dependency injection, and an abstract class when
//    several related classes share real code and state."
//
// COMPARISON
//                          interface              abstract class
//   multiple inheritance   yes (many)             no (one base)
//   fields / state         no instance fields     yes
//   constructors           no                     yes
//   access modifiers       public by default      any
//   default implementation yes (C# 8+)            yes
//   relationship           "can do" (IDisposable) "is a" (Shape)
//
// WHY INTERFACES MATTER IN REAL .NET
//   - Dependency Injection: controllers depend on IPaymentService,
//     not on PaymentService -> easy to swap and to MOCK in unit tests.
//   - Dependency Inversion (the D in SOLID).
//
// EXTRA
//   - Explicit interface implementation: void ILogger.Log() {...} —
//     only callable through the interface.
//   - Common BCL interfaces: IEnumerable<T>, IComparable<T>,
//     IEquatable<T>, IDisposable, IComparer<T>.
// =====================================================================

namespace CSharpConcepts.Concepts;

public static class InterfacesVsAbstractClasses
{
    interface IPaymentMethod
    {
        string Name { get; }
        bool Pay(decimal amount);
        string Receipt(decimal amount) => $"Paid {amount} PLN with {Name}";   // default impl (C# 8)
    }

    interface IRefundable { void Refund(decimal amount); }

    abstract class PaymentBase : IPaymentMethod
    {
        protected decimal TotalProcessed;                 // shared STATE -> abstract class
        public abstract string Name { get; }

        public bool Pay(decimal amount)                   // shared CODE (template method)
        {
            if (amount <= 0) return false;
            bool ok = Process(amount);
            if (ok) TotalProcessed += amount;
            return ok;
        }

        protected abstract bool Process(decimal amount);
    }

    class CardPayment : PaymentBase, IRefundable          // 1 base class + many interfaces
    {
        public override string Name => "Card";
        protected override bool Process(decimal amount) => true;
        public void Refund(decimal amount) => Console.WriteLine($"  refunded {amount} to card");
    }

    class BlikPayment : PaymentBase
    {
        public override string Name => "BLIK";
        protected override bool Process(decimal amount) => amount <= 10_000;
    }

    public static void Run()
    {
        IPaymentMethod[] methods = [new CardPayment(), new BlikPayment()];
        foreach (var m in methods)
        {
            m.Pay(50);
            Console.WriteLine(m.Receipt(50));
            if (m is IRefundable r) r.Refund(10);         // check capability at runtime
        }
    }

    // =================================================================
    // PRACTICE
    // 1. Add PayPalPayment. Which do you inherit/implement and why?
    // 2. Write a fake (mock) IPaymentMethod for a unit test that always
    //    returns false. Why is this easy with an interface and hard with
    //    a concrete class?
    // 3. Interview drill: "Interface or abstract class — when do you use
    //    each?" Answer in under 60 seconds with an example.
    // =================================================================
}
