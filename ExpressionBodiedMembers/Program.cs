using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpressionBodiedMembers
{
    class ExpressionbodiedMembers
    {
        //Expression based method
        public void PrintMessage() => Console.WriteLine("Hello World!");
        //Expression bodied property
        public int square(int x) => x * x;
        //Expression bodied constructor
        public ExpressionbodiedMembers() => Console.WriteLine("constructor called!");
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            ExpressionbodiedMembers obj = new ExpressionbodiedMembers();
            obj.PrintMessage();
            Console.WriteLine(obj.square(5));
        }
    }
}
