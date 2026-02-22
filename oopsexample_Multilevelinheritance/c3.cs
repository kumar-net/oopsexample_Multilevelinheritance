using System;
using System.Collections.Generic;
using System.Text;

namespace oopsexample_Multilevelinheritance
{
    //Syntax: - For inheritance process we use ":" (colon) for derived class.
    //   childclass  : parentclass
    //c3   is sunchild class
    internal class c3 : c2
    {
        public int c3variable = 30;
        public c3() : base()
        {

        }
        public void c3method()
        {
            Console.WriteLine("c3method value is :" + c3variable);
        }
    }
}
