using LibrarySystem.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    public class LibraryBranch :IDisplayable
    {
        public string BranchId { get; private set; }
        public string BranchName { get; private set; }
        public string Address { get; private set; }
        public string Phone { get; private set; }
        public string OpeningHours { get; private set; }
        public Librarian Manager { get; private set; }
        private readonly List<Member> _members = new();
        private readonly List<BookCopy> _copies = new();
        public IReadOnlyList<Member> Members => _members;
        public IReadOnlyList<BookCopy> Copies => _copies;
        public IReadOnlyList<Users> Users 
        {
            get
            {
                List<Users> users = new();
                users.Add(Manager);
                users.AddRange(Members);
                return users;
            }
        }

        private int count = 1;

        public LibraryBranch(string branchId, string branchName, string address, string phone, string openingHours, Librarian manager)
        {
            BranchId = branchId;
            BranchName = branchName;
            Address = address;
            Phone = phone;
            OpeningHours = openingHours;
            Manager = manager;

        }

        public Member RegisterMember(string name, string phone)
        {
            var Member = new Member(name, phone);
            _members.Add(Member);
            return Member;
        }
        public Member RegisterMember(string name, DateOnly? dateofbirth, string email, string phone, DateOnly membershipdate)
        {
            var Member = new Member(name, phone, membershipdate, email, dateofbirth);
            _members.Add(Member);
            return Member;

        }
        public Member FindMember(string id)
        {

            for (int i = 0; i < _members.Count; i++)
            {
                if (_members[i].MemberId == id.ToUpperInvariant())
                    return _members[i];

            }
            throw new InvalidOperationException("Member not found");
        }
        public BookCopy FindCopy(string id)
        {
            for (int i = 0; i < _copies.Count; i++)
            {
                if (_copies[i].CopyId == id.ToUpperInvariant())
                    return _copies[i];
            }
            throw new InvalidOperationException("Book Copy not found");
        }
        public void AddBookCopy(BookCopy copy) => _copies.Add(copy);
        public List<BookCopy> GetAvailableCopies()
        {
            List<BookCopy> avCopies = new List<BookCopy>();
            for(int i = 0; i < _copies.Count; i++)
            {
                if (_copies[i].IsAvailable())
                    avCopies.Add(_copies[i]);
            }
            return avCopies;
        }

        public string ToDisplay()
        {
            return $@"ID : {BranchId}
Name    : {BranchName}
Address : {Address}
Phone   : {Phone}
Opening Hours : {OpeningHours}
Manager : {Manager.Name}
Total Members : {_members.Count}
otal Book Copies : {_copies.Count}";
        }
    }
}
