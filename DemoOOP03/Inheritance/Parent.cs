using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoOOP03.Inheritance
{
    internal class Parent
    {
        #region Attributs
        //private int x;
        //private int y;
        #endregion

        #region Properties
        public int X { get; set; }
        public int Y { get; set; }
        #endregion
        #region Constructors
        public Parent(int x, int y)
        {
            X = x;
            Y = y;
        }
        //public Parent()
        //{


        //}
        #endregion
        #region Methods
        public int Product()
        {
            return X * Y;
        }
        public override string ToString()
        {
            return $"X = {X}, Y = {Y}";
        }

        public void MyFun() 
        {
            Console.WriteLine("I am parent ");
        }
        #endregion
    }
}
