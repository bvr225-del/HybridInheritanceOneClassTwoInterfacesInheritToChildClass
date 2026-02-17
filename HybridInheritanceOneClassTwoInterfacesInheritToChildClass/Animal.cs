using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybridInheritanceOneClassTwoInterfacesInheritToChildClass
{
    internal class Animal //Base Class
    {
        public void Eat()
        {
            Console.WriteLine("Animal is eating");
        }

    }
}
/*
 * By using interface we can implement multiple inheritance.without interface concept we cannot implement multiple inheritance example.
 * In interface we are writing abstract methods,it contains method heading only.there is no body.
 * In Future you can inherit these interface to child class and implement/Write the logic inside of the method as per your requirement.
 * For Future implemention of Method We can go for interfaces.
 */