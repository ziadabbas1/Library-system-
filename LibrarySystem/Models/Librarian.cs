using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    public class Librarian : Users
    {
        public Librarian(string librarianid, string name, string phone, decimal salary, DateOnly hired) : base( name, phone)
        {
            LibrarianId = librarianid;
            Salary = salary;
            Hired = hired;  
        }

        

        
        public string LibrarianId { get; set; } = null!;
        public decimal Salary { get; set; }
        public DateOnly Hired { get; set; }

        public override string ToDisplay()
        {
            return $@"ID   : {LibrarianId}
Name   :  {Name}
Phone  :  {Phone}
Salary :  {Salary:C}
Hired  :  {Hired:dd/MM/yyyy}";
            
        }
    }
}
