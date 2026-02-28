using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace magyar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region elso test adatok
            Console.ForegroundColor = ConsoleColor.Green;
            Person person1 = new Person("Primoz", "Roglic");
            Console.WriteLine(person1.ToString());//<-- ez a ToString() metódus meghívása, amit a Person osztályban felülírtunk, de nem kell meghívni, mert a Console.WriteLine() automatikusan meghívja a ToString() metódust, amikor egy objektumot adunk át neki.
            Employee emp = new Employee( "Tadej","Pogacar",5000);
            Console.WriteLine(emp.ToString());//<-- ez is ToString()
            Console.WriteLine(emp.GetEmail() +" "+ emp.Salary);

            Person person2 = new Employee("Wout", "Van Art", 4000);

            Console.WriteLine();

            Console.WriteLine(person2.FirstName);
            Console.WriteLine(person2.LastName);

            Console.WriteLine();

            #endregion

            #region masodik test adatok

            Console.ForegroundColor= ConsoleColor.Red;
            Console.WriteLine();
            Console.WriteLine("masodik test adatok:");
            Console.WriteLine();
            Person per1 = new Person("test", "vagyok");

            Person per2 = new Person("test", "vagyok");

            if (per1 == per2)
            {
                Console.WriteLine("same");
            }
            else
            {
                Console.WriteLine("different");
            }

            if (per1.Equals(per2))
            {
                Console.WriteLine("same");
            }
           

            Console.WriteLine();
            Console.WriteLine();
            
            #endregion

            #region reference tpye casting

            Console.ForegroundColor = ConsoleColor.White;

            if (person2 is Employee) 
            {
                Console.WriteLine("person2 is Employee");
            }
            if (person1 is Employee)
            {
                Console.WriteLine("person1 is Employee");
            }
            else
            {
                Console.WriteLine("person1 is not Employee");
            }
            if (person2 is Employee)
            {
                //Employee emp2 = person2 as Employee;
                //emp2.GetEmail() ;
                (person2 as Employee).GetEmail(); // rövidebb
            }
            Employee emp3 = (person1 as Employee); // null
            if (emp3 != null)
            {
                Console.WriteLine(emp3.GetEmail());
            }

            Console.WriteLine((person1 as Employee)?.GetEmail());//rövidebb , null-ellenőrzés egyben

            #endregion 

            #region korai kötés
            CEO ceo = new CEO("Egan", "Bernal");
            Console.WriteLine(ceo.GetEmail());
            Employee emp4 = new CEO("Attila","Valter");
            Console.WriteLine(emp4.GetEmail());
            // korai kötés
            #endregion

            #region késői kötés
            Employee emp5 = new CEO("Józsi", "Nagy");
            Console.WriteLine(emp5.GetEmail());

            //késői kötés ->
            //override és virtual kulcsszó miatt (virtual megy mindig a nagyobb helyen lévő oszályban (jelen esetben Employee)
            //az override pedig megy a kisebb hiararchiában lévő osztályba (jelen esetben a CEO) )
            #endregion

            



            object obj = new Person("tom", "pidlock");
            // CLASS HIARARCHY
            // Person -> Employee -> CEO




        }
    }
}
