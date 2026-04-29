using LibrarySystem.Helpers;
using LibrarySystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Service
{
    public class DisplayService
    {
        public void ShowBranchInfo(LibraryBranch branch)
        {
            ThemeHelper.PrintHeader("LIBRARY BRANCH INFO");
            Console.WriteLine(branch.ToDisplay());  
        }
        public void ShowAllUsers(LibraryBranch branch)
        {
            ThemeHelper.PrintHeader("All Registered Users");
            IReadOnlyList<LibraryBranch> users = (IReadOnlyList<LibraryBranch>)branch.Users;
            for(int i = 0; i < branch.Users.Count; i++)
            {
                string header = users[i] is Librarian ? "Librarian Profile" : "Member Profile";
                ThemeHelper.PrintSectionTitle(header);
                Console.WriteLine(users[i].ToDisplay());
            }
        }
        public void ShowAvailableBook(LibraryBranch branch)
        {
            ThemeHelper.PrintHeader("Available Book Copies:");
            List<BookCopy> book = branch.GetAvailableCopies();
            if(book.Count == 0)
            {
                ThemeHelper.PrintWarning("No Available Book Copie Found ");
                return;
            }
            else
            {
                for(int i = 0; i < branch.Copies.Count; i++)
                {
                    Console.WriteLine(branch.Copies[i].ToDisplay());
                }
            }
        }
        
        
        public void ShowAllBookCpies(LibraryBranch branch)
        {
            ThemeHelper.PrintHeader("All Book Copies");
            
            
            if(branch.Copies.Count == 0)
            {
                ThemeHelper.PrintWarning("No Book Copie Found ");
                return;
            }
            else
            {
                for (int i = 0; i < branch.Copies.Count; i++)
                {
                    Console.WriteLine(branch.Copies[i].ToDisplay())   ;

                }
            }
                
        }
        public void ShowMemberHistory(Member member)
        {
            ThemeHelper.PrintHeader($"Member Borrowing History for {member.Name}");
            Console.WriteLine(member.GetHistoryDisplayString());
        }
        public void ShowBoroowSuccess(BookCopy copy, Member member)

        {
            ThemeHelper.PrintSuccess($"Copy {copy.CopyId} :{copy.Book.Title} Boroowed by {member.Name}");
            ThemeHelper.PrintSuccess($"DueDate : {copy.ActiveTransaction!.DueDate: dd//MM//yyyy}");


        }
        public void ShowReturnSuccess(BookCopy copy, decimal fine)
        {
            ThemeHelper.PrintSuccess($"Copy {copy.CopyId} - {copy.Book.Title} Returned");
            if (fine > 0)
                ThemeHelper.PrintWarning($"Late return fine :{fine:f2} EGP");
            else
                ThemeHelper.PrintSuccess("Retuern on date : No Fine Thanks");
        }

        public void ShowRegisterSuccess(Member member)
        {
            ThemeHelper.PrintSuccess($"Member : {member.Name} - {member.MemberId} Registered");
        }
        public void ShowAddCopySuccess(BookCopy copy)
        {
            ThemeHelper.PrintSuccess($"Copy {copy.CopyId} - {copy.Book.Title} Added");
        }

    }
}
