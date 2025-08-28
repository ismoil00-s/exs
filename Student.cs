using System;
using System.Net.NetworkInformation;

namespace examen;

public class Student : Person
{
    private string _programe;
    private int _year;
    private double _fee;
    public Student(string name, string address, string programe, int year, double fee) : base(name, address)
    {
        _programe = programe;
        _year = year;
        _fee = fee;
    }
    public string GetProgram()
    {
        return _programe;
    }
    public int GetYear()
    {
        return _year;
    }
    public double GetFee()
    {
        return _fee;
    }
    public void setProgram(string _programe)
    {
        System.Console.WriteLine(_programe);
    }
    public void setYear(int _year)
    {
        System.Console.WriteLine(_year);
    }
    public void setFee(double _fee)
    {
        System.Console.WriteLine(_fee);
    }
    public override string ToString()
    {
        return base.ToString()+_programe+_year+_fee;
    }
}
