using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

CompositionRoot compRoot = new CompositionRoot();
compRoot.CR();

public class A 
{
    public A() 
    { 
        Console.WriteLine("a");
    } 
}

public class B 
{
    public B() 
    {
        Console.WriteLine("b");
    } 
}

public class CompositionRoot
{
    public void CR()
    {
        A a = new A();
        B b = new B();  
    }
}