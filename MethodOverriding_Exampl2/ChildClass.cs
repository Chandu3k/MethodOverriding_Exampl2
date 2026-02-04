using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodOverriding_Exampl2
{
    internal class ChildClass : BaseClass
    {
        public override int Add(int num1, int num2)
        {
            if (num1 <= 0 || num2 <= 0)
            {
                Console.WriteLine("Values can not be less than Zero:");
                Console.WriteLine("Enter First value:");
                num1 = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter second value:");
            }
            int result = num1 + num2;
            return result;
        }
    }
}
