using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9139_question
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(BuildListUptoN(5)); //0,1,2,3,4,5
            Console.WriteLine(BuildListUptoN(0)); //0
            Console.WriteLine(BuildListUptoN(-1)); //(empty)


        }

        //return a list 0,1...,n
        //e.g - for 5, return ->0->1->2->3->4->5
        //if n is negative, return null
        //use dummy head
        static Node<int> BuildListUptoN(int n)
        {
            return null;
        }
    }
}
