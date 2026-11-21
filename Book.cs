using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem
{
    internal struct Book
    {
        internal string Isbmn;
        internal string Title;
        internal string Author;
        internal bool IsAvailable;
        public Book(string isbmn, string title, string author)
        {
            Isbmn = string.Join('%', isbmn.Split());
            Title = title;
            Author = author;
            IsAvailable = false;
        }
    }
}
