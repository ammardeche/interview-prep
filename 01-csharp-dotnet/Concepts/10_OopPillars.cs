// =====================================================================
// 10 — OOP: THE 4 PILLARS
// =====================================================================
// INTERVIEW DEFINITIONS (one sentence each — memorize):
//   ENCAPSULATION : hide internal state, expose behavior. Data is private
//                   and changed only through methods that keep it valid.
//   ABSTRACTION   : show WHAT an object does, hide HOW. Interfaces and
//                   abstract classes are tools for this.
//   INHERITANCE   : a class reuses and extends another class ("is-a").
//   POLYMORPHISM  : one interface, many implementations. A base reference
//                   calls the derived override at runtime (virtual/override).
//
// TYPES OF POLYMORPHISM
//   compile-time : method OVERLOADING (same name, different params)
//   runtime      : method OVERRIDING (virtual + override)
//
// KEYWORDS
//   virtual  -> can be overridden        override -> overrides it
//   abstract -> must be overridden       sealed   -> cannot inherit/override further
//   new      -> HIDES a base member (not polymorphic — usually a smell)
//   base     -> call base class member
//
// SENIOR ANSWER: "Prefer composition over inheritance." Inheritance
//   creates tight coupling; deep hierarchies are hard to change. Use
//   interfaces + composition, inherit only for true "is-a" relationships.
// =====================================================================

namespace CSharpConcepts.Concepts;

public static class OopPillars
{
    // ENCAPSULATION: balance can't go negative from outside
    class BankAccount
    {
        public decimal Balance { get; private set; }

        public void Deposit(decimal amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Balance += amount;
        }

        public bool TryWithdraw(decimal amount)
        {
            if (amount <= 0 || amount > Balance) return false;
            Balance -= amount;
            return true;
        }
    }

    // ABSTRACTION + INHERITANCE + POLYMORPHISM
    abstract class Shape
    {
        public abstract double Area();
        public virtual string Describe() => $"{GetType().Name} with area {Area():F2}";
    }

    class Circle(double r) : Shape
    {
        public override double Area() => Math.PI * r * r;
    }

    sealed class Rectangle(double w, double h) : Shape
    {
        public override double Area() => w * h;
        public override string Describe() => "Rectangle! " + base.Describe();
    }

    // compile-time polymorphism (overloading)
    static int Add(int a, int b) => a + b;
    static double Add(double a, double b) => a + b;

    // 'new' vs 'override'
    class Animal { public virtual string Speak() => "..."; public string Name() => "Animal"; }
    class Dog : Animal { public override string Speak() => "Woof"; public new string Name() => "Dog"; }

    public static void Run()
    {
        var acc = new BankAccount();
        acc.Deposit(100);
        Console.WriteLine($"withdraw 500 ok? {acc.TryWithdraw(500)}, balance {acc.Balance}");

        List<Shape> shapes = [new Circle(1), new Rectangle(2, 3)];
        foreach (var s in shapes) Console.WriteLine(s.Describe());   // runtime dispatch

        Console.WriteLine($"Add ints: {Add(1, 2)}, Add doubles: {Add(1.5, 2.5)}");

        Animal a = new Dog();
        Console.WriteLine($"override: {a.Speak()}  |  new (hiding): {a.Name()}");  // Woof | Animal
    }

    // =================================================================
    // PRACTICE
    // 1. Add a Triangle shape. Did you need to change any existing code?
    //    That's the Open/Closed principle (design patterns folder: SOLID).
    // 2. Explain why a.Name() prints "Animal" but a.Speak() prints "Woof".
    // 3. Refactor: replace "class Manager : Employee" style inheritance with
    //    composition in a small example of your own.
    // 4. Interview drill: explain all 4 pillars with ONE example (e.g. a
    //    payment system: IPaymentMethod, Card, Blik, PayPal).
    // =================================================================
}
