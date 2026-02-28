using System;
using System.Collections.Generic;
using System.Text;

namespace magyar
{
    class Employee : Person
    {
        int salary;

        public Employee(string firstName, string lastName, int salary) : base(firstName, lastName)
        {
            this.salary = salary;
        }
        public int Salary { get => salary; set => salary = value; }
        public virtual string GetEmail() 
        {
            return $"{firstName}.{lastName}@company.com";
        }
        public override string ToString()
        {
            return  base.ToString() +" ( "+ GetEmail() + " ) ";
        }
        //a base-el hívod meg itt az származtatott osztály toString-jét

    }
}
