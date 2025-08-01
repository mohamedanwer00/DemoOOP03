using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    internal class TypeD: TypeA
    {
        public TypeD()
        {
           // A = 1; // Error: A is private, cannot be accessed here
            // Accessing members of TypeA from TypeD
            // A is private, so it cannot be accessed here
            // B is internal, so it can be accessed here
            B = 2; // OK: B is internal
            C = 3; // OK: C is public
            X= 10; // Error: X is private protected, cannot be accessed here
            // X is private protected, so it cannot be accessed here
            // Y is protected, so it can be accessed here
            Y = 20; // OK: Y is protected
            // Z is protected internal, so it can be accessed here
            Z = 30; // OK: Z is protected internal
        }

    }
}
