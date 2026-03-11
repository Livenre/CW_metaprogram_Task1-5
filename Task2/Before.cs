using System;
using System.Collections.Generic;
using System.Text;

namespace Task2
{
    internal class Before
    {

        // Task 2 before
        public class ServiceA { public ServiceA(ServiceB b) { } }
        public class ServiceB { public ServiceB(ServiceA a) { } }



    }



}
