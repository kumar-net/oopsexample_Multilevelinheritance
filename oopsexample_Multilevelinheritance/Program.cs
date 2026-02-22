namespace oopsexample_Multilevelinheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //check this combinations
            //if you create object for c1 class it will show c1 related variables and methods
            //c1 obj2=new c1();
            //obj2.c1method();
            //if you create object for c2 class,it will show c1 and c2 class variables and methods(beacuse it conatins inheritence)
            //c2 obj3 = new c2();
            //obj3.c1method();
            //obj3.c2method();

            //calling the static method of c1 class
            c1.c1Staticmethod();

            c3 obj = new c3();
            obj.c1method();
            obj.c2method();
            obj.c3method();

            Console.ReadLine();
        }
    }
}
/*  output:

i am c1 static method
c1method value is :10
c2method value is :20
c3method value is :30


*/
