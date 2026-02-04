using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodOverriding_Exampl2
{
    internal class BaseClass
    {
        public virtual int Add(int num1,int num2)
        {
            int result = num1+num2;
            return result;
        }
    }
}
