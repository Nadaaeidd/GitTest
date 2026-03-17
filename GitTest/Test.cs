using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GitTest
{
    internal static class Test
    {
        //public static int sumation(int a,int b)
        //{
        //    return a+b;
        //}
        public static int sumation(ref  int a,ref int b,out int v)
        {
            a = ++a;
            b = ++b;
            v = a * b;
            return a + b;
        }
    }
}
