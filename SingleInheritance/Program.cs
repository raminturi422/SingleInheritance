using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingleInheritance
{
    class Branch
    {
        int branchid;
        string branchname;
        string branchloc;
        internal Branch(int branchid, string branchname, string branchloc)
        {
            this.branchid = branchid;
            this.branchname = branchname;
            this.branchloc = branchloc;
        }
        internal void BranchDisplay()
        {
            Console.WriteLine("Branch Id: " + branchid);
            Console.WriteLine("Branch Name: " + branchname);
            Console.WriteLine("Branch Location: " + branchloc);
        }
    }
    class Employee : Branch
    {
        int empid;
        string empname;
        string designation;
        internal Employee(int empid, string empname, string designation) : base(101, "HYD", "Ameerpet")
        {
            this.empid = empid;
            this.empname = empname;
            this.designation = designation;
        }
        internal void EmployeeDisplay()
        {
            Console.WriteLine("Employee Id: " + empid);
            Console.WriteLine("Employee Name: " + empname);
            Console.WriteLine("Designation: " + designation);

        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee(101, "ram", "IT");
            emp.BranchDisplay();
            emp.EmployeeDisplay();
            Console.ReadLine();
        }
    }
}
