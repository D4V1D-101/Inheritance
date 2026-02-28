using System;
using System.Collections.Generic;
using System.Text;

namespace magyar
{
    // sealed class: cannot be inherited 
    sealed class CEO : Employee
    {


        public CEO(string firstName, string lastName) : base(firstName, lastName, 10000)
        {
        }
        public override string GetEmail()
        {
            return "ceo@comapny.com";
        }


    }

    //class President : CEO
    //{
    //    public President(string firstName, string lastName) : base(firstName, lastName)
    //    {
    //    }
    //}
    // HIÁBA PRÓBÁLOK SZÁRMAZTATNI A CEO-ból, NEM LEHET, MERT A CEO OSZTÁLY SEALED, VAGYIS NEM LEHET BELŐLE SZÁRMAZTATNI.

}
