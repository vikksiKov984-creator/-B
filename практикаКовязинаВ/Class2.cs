using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace практикаКовязинаВ
{
    internal class Person
    {
        public Person(string personName, 
            int personAge)  
        {
            Name = personName;
            Age = personAge;
        }

        // Метод
        public void SayHello()
        {
            Console.WriteLine($"Привет, я {Name}, мне {Age} лет!");
        }
    }
}


