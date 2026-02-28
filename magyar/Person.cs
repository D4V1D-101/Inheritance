using System;
using System.Collections.Generic;
using System.Text;

namespace magyar
{

    // az ősosztálynak is van ősosztálya , az object, de azt nem kell megadni, mert minden osztály implicit módon származik az object osztályból
    class Person : object //<-- ez implicit módon benne van minden osztályban
    {
        protected string firstName;

        protected string lastName;

        public Person(string firstName, string lastName)
        {
            this.firstName = firstName;
            this.lastName = lastName;
        }

        public string FirstName { get => firstName; set => firstName = value; }
        public string LastName { get => lastName; set => lastName = value; }
        public string Name => $"{FirstName} {LastName}";

        public override string ToString()
        {
            return Name;
        }
        public override bool Equals(object? obj)
        {
            if (!(obj is Person))
            {
                return false;
            }
            
            Person Other = obj as Person;
            return firstName == Other.firstName && Other.lastName == lastName;

        }



    }
}
