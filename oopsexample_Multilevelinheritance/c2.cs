using System;
using System.Collections.Generic;
using System.Text;

namespace oopsexample_Multilevelinheritance
{
    //Syntax: - For inheritance process we use ":" (colon) for derived class.
    // childclass  : parentclass
    //c2 is child class
    internal class c2 : c1
    {
        public int c2variable = 20;
        public c2() : base()
        {

        }
        public void c2method()
        {
            Console.WriteLine("c2method value is :" + c2variable);
        }
    }
}
