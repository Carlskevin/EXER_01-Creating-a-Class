using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Belleza_CaO
{
    internal class Person
    {
        // Class Members 
        public string name;
        public int age;
        public string gender;

        //Method Display 
        public void Greet()
        {
            Console.WriteLine("My name is " + name + " and my age is " +  age + " my gender is " + gender);
            Console.ReadKey();
        }
    }
}
