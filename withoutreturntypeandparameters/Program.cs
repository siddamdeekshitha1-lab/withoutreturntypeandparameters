using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace withoutreturntypeandparameters
{
    class MyClass
    {
        public void Add()
        {
            int a, b, c;
            a = 10;
            b = 20;
            c = a + b;
            Console.WriteLine("add result of two numbers:" + c);
        }
        public void Greet()
        {
            string aa;
            aa = "Hello  ..!";
            Console.WriteLine(aa + " Welcome to methods");
        }
    }
    //===========================WithParemeters and WithOut ReturnType==============================
    class Calculations
    {
        public void Addition(string fname,string lname)
        {
            Console.WriteLine("yoour full name is :" + fname + lname);
        }
        public void add(int num1,int num2)
        {
            Console.WriteLine("your first number is:" + num1);
            Console.WriteLine("your second number  is :" + num2);
            Console.WriteLine("Sum of two numbers:" + num1 + num2);
        }
    }
    //==========================Task=================================
    class task
    {
        public void name()
        {
            string firstname, secondname,fullname;
            firstname = "Deekshitha.";
            secondname = "Janardhan";
            fullname = firstname + secondname;
            Console.WriteLine("your full name is:" + fullname);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            MyClass obj=new MyClass();
            obj.Add();
            obj.Greet();
            Console.WriteLine("methods with parameters and without return type");
            Calculations cal=new Calculations();
            cal.Addition("Deekshitha.", "Janardhan");
            cal.add(100 , 270);
            task n=new task();
            n.name();
        }

    }
}
