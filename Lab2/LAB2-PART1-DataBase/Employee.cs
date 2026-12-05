using System;
using System.Collections.Generic;
using System.Text;

namespace LAB2_PART1_DataBase
{
    public class Employee
    {
        public string Name;
        public int Rating;
        public Employee(string Name, int Rating)
        {
            this.Rating = Rating;
            this.Name = Name;
        }
    }
}
