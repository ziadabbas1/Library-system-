using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    internal class Branch
    {
        private string ID {  get; set; }
        private string Name { get; set; }
        private string Address { get; set; }
        private string Phone { get; set; }
        private DateTime OpeningHours { get; set; }
        private Librarian? Manager { get; set; }
        private int TotalMember {  get; set; }
        private int TotalBookCopies { get; set; }


    }
}
