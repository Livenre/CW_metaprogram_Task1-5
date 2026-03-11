using System;
using System.Collections.Generic;
using System.Text;
using Task2;

namespace Task2
{
    public interface IA
    {
        void ExacuteA()
        {
            //sdelat`
        }
    }
    public interface IB
    {
        void ExacuteB()
        {
            //sdelat`
        }
    }

    class cordinator
    {
        private readonly IA _a;
        private readonly IB _b;
        public cordinator(IA a, IB b)
        {
            _a = a;
            _b = b;
        }
        public void Run()
        {
            _a.ExacuteA();
            _b.ExacuteB();
        }
    }

}
