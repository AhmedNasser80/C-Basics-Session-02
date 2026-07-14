using System;
using System.Collections.Generic;
using System.Text;

namespace C_02G01
{
    internal class Student
    {
        public string Name;
        public int Age;

        public override string ToString()
        {
            return $"Name:{Name} , Age: {Age}";
        }
    }
}
