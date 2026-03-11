using System;
using System.Collections.Generic;
using System.Text;

//Tast1
//After

Console.WriteLine("Task 1 (solution): lifecycle choice.");

var registrations = new Dictionary<string, Lifetime>
{
["AppConfig"] = Lifetime.Singleton,
["RequestContext"] = Lifetime.Scoped,
["MemoryCache"] = Lifetime.Singleton
};

foreach (var pair in registrations)
{
Console.WriteLine($"{pair.Key} -> {pair.Value}");
}

Console.WriteLine("Reason: config/cache shared app-wide, request context must be per operation.");

public class AppConfig { }
public class RequestContext { }
public class MemoryCache { }

public enum Lifetime
{
    Singleton,
    Scoped,
    Transient
}

