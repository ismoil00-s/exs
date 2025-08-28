using System;

namespace examen;

public class Staff : Person
{
    private string _school;
    private double _pay;

    public Staff(string name, string address, string school, double pay) : base(name, address)
    {
        _school = school;
        _pay = pay;
    }
    public string GetSchole()
    {
        return _school;
    }
    public void setSchole(string _school)
    {
        System.Console.WriteLine(_school);
    }
    public double GetPay()
    {
        return _pay;
    }
    public void setPay(string _pay)
    {
        System.Console.WriteLine(_pay);
    }
    public override string ToString()
    {
        return base.ToString()+_school+_pay;
    }
}
