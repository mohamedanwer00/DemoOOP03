using DemoOOP03.Inheritance;

namespace DemoOOP03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region class Car
            //Car C1;
            //C1 = new Car();
            ////C1 = new Car(1, "BMW", 400);
            //Console.WriteLine(C1);
            #endregion

            #region constructors
            //Car C1 = new Car(1, "BMW", 400);
            //Console.WriteLine(C1);
            //Car C2 = new Car(2, "BYD", 230);
            //Console.WriteLine(C2);

            //Car C3 = new Car(3, "BYD");
            //Console.WriteLine(C3);

            //Car C4 = new Car(4);            
            //Console.WriteLine(C4);
            #endregion

            #region inheritance
            //Parent parentObj = new Parent(10, 20);
            //parentObj.X = 5;
            //parentObj.Y = 6;
            //Console.WriteLine(parentObj);
            //int result = parentObj.Product();
            //parentObj.MyFun();

            //Child childObj = new Child(10, 20, 30);
            //childObj.X = 5;
            //childObj.Y = 6;
            //childObj.Z = 7;
            //Console.WriteLine(childObj);
            //Console.WriteLine(childObj.Product());
            //int result = childObj.Product();
            //childObj.MyFun();



            #endregion

            #region Access Modifiers
            //TypeA typeA = new TypeA();
            //// TypeAObj.A = 10; // Error: A is private
            //TypeAObj.B = 20; // OK: B is internal
            //TypeAObj.C = 30; // OK: C is public
            //// TypeAObj.X = 40; // Error: X is private protected
            //// TypeAObj.Y = 50; // Error: Y is protected
            //// TypeAObj.Z = 60; // Error: Z is protected internal
            //TypeB TypeBObj = new TypeB();
            //TypeBObj.AccessTypeA(); // Accessing TypeA from TypeB
            #endregion
        }
    }
}
