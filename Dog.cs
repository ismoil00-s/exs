using System;

namespace examen;

public class Dog : Animal
{
    public Dog(string name) : base(name)
    {
    }
    public override void Greets()
    {
        System.Console.WriteLine("Woof");
    }
    public void Greets(Dog dog)
    {
        System.Console.WriteLine("Wooooooooof");
    }
}
