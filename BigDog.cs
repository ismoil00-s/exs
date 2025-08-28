using System;

namespace examen;

public class BigDog : Animal
{
    public BigDog(string _name) : base(_name)
    {
    }
    public override void Greets()
    {
        System.Console.WriteLine("woooooow");
    }
    public  void Greets(Dog dog)
    {
        System.Console.WriteLine("wwwwwwwwwooooooooooow");
    }
    public void Greets(BigDog big)
    {
    System.Console.WriteLine("wowowowowowoow");   
    }

}
