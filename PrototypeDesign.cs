// Intent -
// Create new objects by copying (cloning) an existing instance (the prototype)
// rather than constructing them from scratch with `new`.

// Motivation -
// 1. Expensive or complex setup: When creating an object from scratch is costly
//    (e.g., loading game assets, DB/network calls, or configuring many fields),
//    cloning a pre-configured prototype is faster and simpler.
// 2. Decoupling from concrete classes: Calling code only needs to know the
//    base interface/abstract class (`Cloneable`) and call `.Clone()`, without
//    depending on the exact subclass (`NPC`, `Boss`, etc.).
// 3. Respecting encapsulation: External code cannot access `private` fields
//    (like `name`, `health`, `height`), so the class itself handles copying
//    its own internal state via `Clone()` and a copy constructor.

// Code Example -
// (Your `Cloneable` + `NPC` implementation below!)

namespace PrototypeDesign;

public abstract class Cloneable
{
    public abstract Cloneable Clone();
}

public class NPC : Cloneable
{
    private string name = "";
    private decimal height;
    private int health;

    public NPC(int Health, string Name, int Height)
    {
        this.health = Health;
        this.name = Name;
        this.height = Height;
    }

    //creating the copy constructor 
    public NPC(NPC createdNPC)
    {
        this.name = createdNPC.name;
        this.height = createdNPC.height;
        this.health = createdNPC.health;
    }
    public override Cloneable Clone()
    {
        return new NPC(this);
    }
    public void Print()
    {
        Console.WriteLine($"Name: {name}, Health: {health}, Height: {height}");
    }
}

public class Program
{
    public static void Main()
    {
        NPC original = new NPC(100, "Goblin", 5);
        NPC clone = (NPC)original.Clone();
        clone.Print();

    }
}