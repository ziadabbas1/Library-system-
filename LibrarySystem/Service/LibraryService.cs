using LibrarySystem.Helpers;
using LibrarySystem.Models;
using OOPProject.Extentions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Service
{
    public class LibraryService
    {
        public LibraryService(LibraryBranch branch, DisplayService displayService)
        {
            _branch = branch;
            _displayService = displayService;
        }

        private readonly LibraryBranch _branch;
        private readonly DisplayService _displayService;

        public void HandleBorrow()
        {
            string memberId = ThemeHelper.Prompt("Member Id ").NoramlizeId();
            Member member = _branch.FindMember(memberId);
            _displayService.ShowAvailableBook(_branch);
            string copyId = ThemeHelper.Prompt("Copy Id ").NoramlizeId();
            BookCopy bookCopy = _branch.FindCopy(copyId);
            bookCopy.Borrow(member);
            _displayService.ShowBoroowSuccess(bookCopy,member);
        }
        public void HandleReturn() 
        {
            string copyId = ThemeHelper.Prompt("Copy Id ").NoramlizeId();
            BookCopy book = _branch.FindCopy(copyId);
            decimal fine = book.Return();
            _displayService.ShowReturnSuccess(book, fine);
        }
        public void HandleHistory()
        {
            string memberId = ThemeHelper.Prompt("Member Id ").NoramlizeId();
            Member member = _branch.FindMember(memberId);
            _displayService.ShowMemberHistory(member);
        }

        public void HandelRegisterMember()
        {
            string fullname = ThemeHelper.Prompt("Full Name");
            string phone = ThemeHelper.Prompt("Phone");
            if (!phone.IsPhobneValid())
                throw new InvalidOperationException("Phone is not valid");
            string email = ThemeHelper.Prompt("Email");
            if (!email.IsEmailValid())
                throw new InvalidOperationException("Email is not valid");
            Member member = _branch.RegisterMember(fullname,null, email,phone,DateOnly.FromDateTime(DateTime.Today));
            _displayService.ShowRegisterSuccess(member);
        }

    }
}
