using System;
using System.Collections.Generic;
using System.Text;

namespace oopsExample_Singlelevelinheritance_2
{
    
        //Here branches is base class/ super class/ parent class
        //Here employee is child class (derived class/sub class/child class)
        //employee inheriting from branches
        //Syntax: - For inheritance process we use ":" (colon) for derived class.
        //   childclass  : parentclass
        internal class employee : branches
        {
            public int empid, eage;
            public string enmae, eaddress;
            public void getempdata()
            {
                Console.WriteLine("enter employee Id details");
                empid = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("enter employee age");
                eage = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("enter employee name");
                enmae = Console.ReadLine();
                Console.WriteLine("enter employee address");
                eaddress = Console.ReadLine();
            }
            public void displayempdata()
            {
                Console.WriteLine("branch name is" + bname);
                Console.WriteLine("branch id is" + bcode);
                Console.WriteLine("branch address is" + baddress);
                Console.WriteLine("employee id is" + empid);
                Console.WriteLine("employee age is" + eage);
                Console.WriteLine("employee name is" + enmae);
                Console.WriteLine("employee address is" + eaddress);
            }

            static void Main(string[] args)
            {
                Console.WriteLine(branches.collegeName);
                // Here because of the new operator it will allocate memory for branch class instance variables & employee class instance variables 
                employee e1 = new employee();
                e1.getdata(); // base class method
                e1.getempdata();//we can also access branches methods here
                e1.displaydata(); // base class method
                e1.displayempdata();//derived/child class method
                Console.ReadLine();
            }
        }
}


