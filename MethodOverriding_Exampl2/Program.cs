using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodOverriding_Exampl2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BaseClass obj = new BaseClass();
            Console.WriteLine("Base Clas Method result:"+obj.Add(-3, 8));

            ChildClass obj1 = new ChildClass();
            Console.WriteLine("Child Class Method result:" + obj1.Add(-3, 8));
            Console.ReadLine();
        }
    }
}
