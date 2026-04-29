using LibrarySystem.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    abstract public class Users : IDisplayable
    {
        public Users( string name, string phone)
        {
          
            Name = name;
            Phone = phone;
            
        }

       
        public string Name { get; set; }
        public string Phone { get; set; }

        public abstract string ToDisplay();
        

        


    }
}
