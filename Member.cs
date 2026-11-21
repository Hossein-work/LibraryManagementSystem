using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem
{
    internal struct Member
    {
        internal int Id;
        internal string Name;

        public Member(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
