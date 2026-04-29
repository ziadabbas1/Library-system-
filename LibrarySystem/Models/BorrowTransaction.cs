using LibrarySystem.Contract;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    public class BorrowTransaction : IDisplayable
    {
        public BorrowTransaction( Member member, BookCopy bookCopy,int loanDays)
        {
            TransactionId = $"#{count++}";
            member = member;
            bookCopy = bookCopy;
            BorrowDate = DateOnly.FromDateTime(DateTime.Today);
            DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(loanDays));
            ReturnDate = null;
        }
        private int count = 1001;
        public string TransactionId { get;private set; }
        public Member member { get; private set; }
        public BookCopy bookCopy { get; private set; }
        public DateOnly BorrowDate { get; private set; }
        public DateOnly DueDate     { get; private set; }
        public DateOnly? ReturnDate { get; private set; }
        private const decimal _fineDay= 10;
        private const string _dateFormat = "dd/MM/yyyy";

        public bool IsReturned()=> ReturnDate.HasValue;
        public decimal CalculateFine()
        {
            DateOnly effData = ReturnDate ?? DateOnly.FromDateTime(DateTime.Today);
            int overduedays = effData.DayNumber - DueDate.DayNumber;
            return overduedays > 0 ? overduedays * _fineDay:0;
        }
        public  decimal CalculateFine(DateOnly returDate)
        {
            int overduedays = returDate.DayNumber - DueDate.DayNumber;
            return overduedays >0 ? overduedays * _fineDay:0;
        }
        public void MarkReturned(DateOnly returnDate)=> ReturnDate = returnDate;
        


        public string ToDisplay()
        {
            string status = ReturnDate.HasValue ? "Returned" : "Active";
            decimal fine = CalculateFine();
            string returnInfo = ReturnDate.HasValue ? ReturnDate.Value.ToString(_dateFormat) : "Not returned yet";
            string fineLine = fine > 0 ? $"{fine:F2} EGB" : "None";
            return $@"── Transaction {TransactionId} ──────────────
Book    :  {bookCopy.Book.ToDisplay}
Copy ID :  {bookCopy.CopyId}
Borrowed:  {BorrowDate.ToString(_dateFormat)}
Due     :  {DueDate.ToString(_dateFormat)}
Returned:  {returnInfo}
Status  :  {status}
Fine    :  {fineLine}

"

;
        }
    }
}
