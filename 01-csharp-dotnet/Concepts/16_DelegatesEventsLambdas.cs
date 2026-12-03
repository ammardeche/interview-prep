// =====================================================================
// 16 — DELEGATES, EVENTS, LAMBDAS, CLOSURES
// =====================================================================
// INTERVIEW DEFINITION:
//   "A delegate is a type-safe reference to a method — like a variable
//    that holds a function. Func<T,TResult> returns a value, Action<T>
//    returns void, Predicate<T> returns bool. A lambda is a short way to
//    write an anonymous method. An event is a delegate with restrictions:
//    outside code can only subscribe (+=) or unsubscribe (-=), and only
//    the owner can raise it. Events implement the Observer pattern."
//
// KEY POINTS
//   - Delegates are MULTICAST: one delegate can call several methods.
//   - CLOSURE: a lambda can capture outer variables. The variable (not
//     its value) is captured -> classic loop bug (see Run()).
//   - Events + forgetting -= = memory leak (file 04).
//   - Standard event signature: EventHandler<TEventArgs>(object? sender, TEventArgs e)
//   - Raise safely: MyEvent?.Invoke(this, args);
//   - LINQ is built on Func<> delegates.
// =====================================================================

namespace CSharpConcepts.Concepts;

public static class DelegatesEventsLambdas
{
    delegate int MathOp(int a, int b);   // custom delegate type

    class PaymentProcessor
    {
        public event EventHandler<decimal>? PaymentCompleted;

        public void Pay(decimal amount)
        {
            Console.WriteLine($"  processing {amount}");
            PaymentCompleted?.Invoke(this, amount);    // raise
        }
    }

    public static void Run()
    {
        MathOp add = (a, b) => a + b;
        Console.WriteLine($"custom delegate: {add(2, 3)}");

        Func<int, int> square = x => x * x;
        Action<string> log = msg => Console.WriteLine($"  log: {msg}");
        Predicate<int> isEven = x => x % 2 == 0;
        Console.WriteLine($"Func: {square(4)}, Predicate: {isEven(3)}");
        log("Action called");

        // Multicast
        Action multi = () => Console.Write("  first ");
        multi += () => Console.WriteLine("second");
        multi();

        // Events
        var processor = new PaymentProcessor();
        EventHandler<decimal> sendEmail = (_, amt) => Console.WriteLine($"  email: paid {amt}");
        processor.PaymentCompleted += sendEmail;
        processor.PaymentCompleted += (_, amt) => Console.WriteLine($"  audit: {amt}");
        processor.Pay(120);
        processor.PaymentCompleted -= sendEmail;
        processor.Pay(5);
        // processor.PaymentCompleted.Invoke(...)  // compile error outside the class: that's the point of 'event'

        // Closure: captures the VARIABLE
        int counter = 0;
        Func<int> next = () => ++counter;
        next(); next();
        Console.WriteLine($"closure counter = {counter}");   // 2

        // Higher-order function: method that takes a function
        Console.WriteLine($"Apply twice: {ApplyTwice(x => x + 10, 1)}");
    }

    static int ApplyTwice(Func<int, int> f, int x) => f(f(x));

    // =================================================================
    // PRACTICE
    // 1. Write List<int> Filter(List<int> items, Func<int,bool> rule) and
    //    call it with 3 different lambdas. (This is how LINQ Where works.)
    // 2. Create a StockTicker with event PriceChanged and two subscribers.
    // 3. Why does "event" exist if a public delegate field also works?
    // 4. Interview drill: "Func vs Action vs Predicate?"
    // =================================================================
}
