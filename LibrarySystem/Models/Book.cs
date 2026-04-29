using LibrarySystem.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    public class Book : IDisplayable
    {
        public Book(string iSBN, string title, string authorName, string category, int publicationYear)
        {
            ISBN = iSBN;
            Title = title;
            AuthorName = authorName;
            Category = category;
            PublicationYear = publicationYear;
        }

        public Book(string iSBN, string title): this(iSBN,title,"unknown","General",0)
        { }

        public string ISBN { get;private set; }
        public string Title {  get; private set; }
        public string AuthorName { get; private set; }
        public string Category { get; private set; }
        public int PublicationYear { get; private set; }

        public string ToDisplay() => $"[{ISBN}] \"{Title} \" by {AuthorName} ({PublicationYear}) - {Category}";
        
    }
}
