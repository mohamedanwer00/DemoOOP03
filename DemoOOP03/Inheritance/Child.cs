using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoOOP03.Inheritance
{
    internal class Child : Parent
    {
        #region properties
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }
        #endregion
        #region constructors
        //public Child(int x, int y, int z)
        //{
        //    X = x;
        //    Y = y;
        //    Z = z;
        //}
        public Child(int x, int y, int z) : base(x, y)
        {
            Z = z;
        } // Call the base class constructor
        #endregion
        #region methods
        public override string ToString()
        {
            return base.ToString() + $", Z = {Z}";
        }
        public new int Product()
        {
            return base.Product() * Z;
        }
        public new void MyFun()
        {
            Console.WriteLine("I am child");
        }

        #endregion
    }
}
