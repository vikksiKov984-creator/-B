using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace практикаКовязинаВ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person person1 = new Person("Вика", 17);
            person1.SayHello();

            // Пробуем задать возраст 150
            Person person2 = new Person("Вика", 150);
            person2.SayHello();

            // Пробуем задать возраст -5
            Person person3 = new Person("Вика", -5);
            person3.SayHello();
        }
    }
}
    

