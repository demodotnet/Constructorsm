using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructorsm
{
    /*
     * Constructors: Constructor is a special type of method.
     * used to initalize varibles.
     * there is no return type.
     * There are 2 types of constructors:
     * 1)Instance Constructor or Non static constructor.
     * 2)Static Constructor
     * 
     * Instance Constructor:
     * 1)Default Constructor
     * 2)Parameterised constructor
     * 3)copy 
     * 4)private
     * 
     * Default Constructor:
     * System Defined default constructor
     * User defined default constructor.
     * 
     * 
     * 
     * 
     */
    class Employee
    {
        int eid;
        string ename;
        double esal;
        //user defined default constructor.
        /*if a programmer defines a constructor which is not having
         * any parameters is called as user defined default constructor.
         * 
         * drawback:
         * default constructor will initalize the same values to all
         * the objects.
         * 
         * purpose of user defined default constructor:
         * In real time we will not use default
         * constructor to initialize instance varibles.
         * we will use default constructor to declare the connection string and so on..
         * 
         */
        internal Employee()
        {
            eid = 101;
            ename = "ABC";
            esal = 25000;
        }
        internal void DisplayEmployee()
        {
            Console.WriteLine("Employee id is " + eid);
            Console.WriteLine("employee name is "+ename);
            Console.WriteLine("Employee sal is "+esal);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee e = new Employee();
            e.DisplayEmployee();
            Employee emp = new Employee();
            emp.DisplayEmployee();
        }
    }
}
