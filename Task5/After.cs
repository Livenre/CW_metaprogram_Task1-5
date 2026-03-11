using System;
using System.Collections.Generic;
using System.Text;

var c = new MiniContainer();
c.Register<ILogger>(_ => new ConsoleLogger(), Lifetime.Singleton);
c.Register<IService>(x => new Service(
x.Resolve<IRepo>(), x.Resolve<ILogger>()), Lifetime.Scoped);

try
{
    c.Validate();

    Console.WriteLine("Додаток успішно запущено.");
}
catch (Exception ex)
{
    Console.WriteLine($"Fail-fast: {ex.Message}");
}

public interface ILogger { }
public class ConsoleLogger : ILogger { }
public interface IRepo { }
public interface IService { }
public class Service : IService
{
    public Service(IRepo repo, ILogger logger) 
    {
    }
}

public enum Lifetime 
{ 
    Singleton, 
    Scoped, 
    Transient 
}

public class MiniContainer
{
    private readonly HashSet<Type> _registeredTypes = new();

    public void Register<T>(Func<MiniContainer, T> factory, Lifetime lifetime)
    {
        _registeredTypes.Add(typeof(T));
    }

    public T Resolve<T>() => default;

    public void Validate()
    {
        if (!_registeredTypes.Contains(typeof(IRepo)))
        {
            throw new Exception("Тип IRepo не зареєстровано");
        }
        if (!_registeredTypes.Contains(typeof(ILogger)))
        {
            throw new Exception("Тип ILogger не зареєстровано");
        }
    }
}