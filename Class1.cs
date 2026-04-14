using System;

public interface IName
{
	string GetName();
}

public class Person : IName
{
	public string GetName()
	{
		return "";
	}
}

public class Student : IName
{
	public string GetName()
	{
		return "";
	}
}

public class Teacher : IName
{
	public string GetName()
	{
		return "";
    }
}

public class Caller
{
    public void Call(IName name)
    {
        Console.WriteLine(name.GetName());
    }
}
