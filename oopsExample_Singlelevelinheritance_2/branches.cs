using System;
using System.Collections.Generic;
using System.Text;

namespace oopsExample_Singlelevelinheritance_2
{
    internal class branches  //base class/ super class/ parent class)
    {
        public static string collegeName;//static variable
        static branches()
        {
            collegeName = "cbitcollege";
        }
        public int bcode;
        public string bname, baddress;//2 variables having same datatype we can write like this way.
        public void getdata()
        {
            Console.WriteLine("enter branch code");
            bcode = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("enter branchname");
            bname = Console.ReadLine();
            Console.WriteLine("enter branch address");
            baddress = Console.ReadLine();
        }
        public void displaydata()
        {
            Console.WriteLine("branch code is" + bcode);
            Console.WriteLine("branch name is" + bname);
            Console.WriteLine("branch address is" + baddress);
        }
    }
}
