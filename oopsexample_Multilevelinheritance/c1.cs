using System;
using System.Collections.Generic;
using System.Text;

namespace oopsexample_Multilevelinheritance
{
    internal class c1  //parent class
    {
        public int c1variable = 10;
        public c1() : base()
        {

        }
        public void c1method()
        {
            Console.WriteLine("c1method value is :" + c1variable);
        }
        public static void c1Staticmethod()
        {
            Console.WriteLine("i am c1 static method");
        }
    }
}
