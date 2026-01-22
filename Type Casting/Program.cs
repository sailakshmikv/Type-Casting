using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Type_Casting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double d = 123.78 ;
            int i ;
            i =  Convert. ToInt32(d);
            Console.WriteLine(" the value of d is : " + d);
            Console.WriteLine(" the value of i is " + i);
            Console.ReadLine();
        }
    }
}
