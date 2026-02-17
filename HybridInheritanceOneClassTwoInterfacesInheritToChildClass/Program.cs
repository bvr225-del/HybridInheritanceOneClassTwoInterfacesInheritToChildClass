using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybridInheritanceOneClassTwoInterfacesInheritToChildClass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dog dogObj = new Dog();
            dogObj.Run();
            dogObj.Eat();
            dogObj.Swim();
            dogObj.X = 200;//assiging the data to property(Syntax:objectname.propertyname=value;)
            Console.WriteLine(dogObj.X);//Accessing the Property Data(Syntax:objectname.propertyname;)
            int result = dogObj.X;
            Console.ReadLine();
        }
    }
}
