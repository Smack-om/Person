using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaOOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person person = new Person("Маша", 25);
            person.SayHello();
        }
    }
}
