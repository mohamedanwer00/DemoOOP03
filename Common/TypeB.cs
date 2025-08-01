using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    internal class TypeB
    {
        public void AccessTypeA()
        {
            TypeA typeA = new TypeA();
            //typeA.A = 10; // Error: A is private
            typeA.B = 20; // OK: B is internal
            typeA.C = 30; // OK: C is public
            //typeA.X = 40; // Error: X is private protected
            //typeA.Y = 50; // Error: Y is protected
            //typeA.Z = 60; // Error: Z is protected internal
        }
    }
}
