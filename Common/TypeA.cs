using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    internal class TypeA
    {
        TypeA TypeAObj= new TypeA();

        // This class demonstrates different access modifiers in C#
        // Access modifiers:
        // 1. private: Accessible only within the same class.
        // 2. internal: Accessible within the same assembly.
        // 3. public: Accessible from any other code in the same assembly or another assembly that references it.
        // 4. protected: Accessible within the same class and in derived classes.
        // 5. private protected: Accessible within the same class and in derived classes, but only within the same assembly.
        // 6. protected internal: Accessible within the same assembly and in derived classes in any assembly.

        private int A = 1;
        internal int B = 2;
        public int C = 3;


        private protected int X = 10;
        protected int Y = 20;
        protected internal int Z = 30;

    }
}
