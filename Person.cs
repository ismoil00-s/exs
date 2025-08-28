using System;

namespace examen;

public class Person
{
    private string _name;
    private string _address;

    public Person(string name, string address)
    {
        _name = name;
        _address = address;
    }
    public string GetName()
    {
        return _name;
    }
    public string GetAdres()
    {
        return _address;
    }
    public void SetAdress(string _adress)
    {
        System.Console.WriteLine(_adress);
    }
    public virtual string toString()
    {
        return _name + _address;
    }

}
