using LibrarySystem.Contract;
using LibrarySystem.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    public class BookCopy :IDisplayable
    {
        

        public BookCopy(string copyId, string condition , CopyStatus status , Book book)
        {
            CopyId = copyId;
            Condition = condition;
            Status = status;
            Book = book;
        }

        public string CopyId {  get; private set; }
        public string Condition { get; private set; }
        public CopyStatus Status { get; private set; }
        public Book Book { get; private set; }
        public BorrowTransaction? ActiveTransaction { get; private set; }

        public bool IsAvailable()=> Status == CopyStatus.Available;

        public string ToDisplay()=>  $"Copy [{CopyId}] - {Book.Title} | Condition: {Condition} | {Status} ";



        public void Borrow(Member member , int loanDays =14)
        {
            if (!IsAvailable())
                throw new InvalidOperationException($"Copy {CopyId} is Not Available");
            Status = CopyStatus.Borrowed ;

            ActiveTransaction= new BorrowTransaction(member , this ,loanDays) ;
            member.AddTransaction(ActiveTransaction) ;
        }

        public decimal Return()
        {
            if (ActiveTransaction == null)
                throw new InvalidOperationException("No Activ Transaction");
            if (Status != CopyStatus.Borrowed)
                throw new InvalidOperationException($"Copy {CopyId}  Not Borrowed ");
            ActiveTransaction.MarkReturned(DateOnly.FromDateTime(DateTime.Today));
            decimal fine = ActiveTransaction.CalculateFine();
            Status = CopyStatus.Available;
            ActiveTransaction= null ;
            return fine;
        }

    }
}
