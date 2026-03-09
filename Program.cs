using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace constructor_overloading
{
    public class constructoroverloading
    {
        public string name;
        public int age;

        public constructoroverloading()
        {
}
        public constructoroverloading(string name)
        {
            this.name = name;
        }
        public constructoroverloading(string name, int age)
        {
            this.name = name;
            this.age = age;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            constructoroverloading obj1 = new constructoroverloading();
            constructoroverloading obj2 = new constructoroverloading("bala");
            constructoroverloading obj3 = new constructoroverloading("krishna", 30);
            Console.WriteLine("Object 1: Name = {0}, Age = {1}", obj1.name, obj1.age);
            Console.WriteLine("Object 2: Name = {0}, Age = {1}", obj2.name, obj2.age);
            Console.WriteLine("Object 3: Name = {0}, Age = {1}", obj3.name, obj3.age);
        }
    }
}
