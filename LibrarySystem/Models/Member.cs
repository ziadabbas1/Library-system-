using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    public class Member : Users
    {
        public Member ( string name, string phone, DateOnly membershipDate, string? email ,DateOnly? dateOfBirth) : base( name, phone)
        {
            MemberId = $"MEM-{count++:D03}";
            MembershipDate = membershipDate;
            Email = email;  
            DateOfBirth = dateOfBirth;

        }
        public Member(string name, string phone) : this(name, phone, DateOnly.FromDateTime(DateTime.Today), null, null)
        {

        }
        
        private int count = 1;
        public string MemberId { get; private set; }
        public DateOnly? DateOfBirth { get; private set; }
        public DateOnly MembershipDate { get; private set; }
         public string Email { get; private set; }
      
        private readonly List<BorrowTransaction> _transactions = new();
        public IReadOnlyList<BorrowTransaction> Transaction=>_transactions;

        public void AddTransaction( BorrowTransaction transaction)
        {
            _transactions.Add(transaction);
        }
        public string GetHistoryDisplayString()
        {
            if (Transaction.Count == 0) 
                return "No transactions found";
                StringBuilder result = new ();
            for(int i = 0; i < Transaction.Count; i++)
            {
               result.Append(Transaction[i].ToDisplay()) ;
            }
            return result.ToString();
            
            
        }

        public override string ToDisplay()
        {
            return $@"ID   : {MemberId}
Name   :  {Name}
Phone  :  {Phone}
email  :  {Email ?? "N/A"}
Joind  :  {MembershipDate:dd/MM/yyyy}
Borrows:  {Transaction.Count}";
        }
    }
}
