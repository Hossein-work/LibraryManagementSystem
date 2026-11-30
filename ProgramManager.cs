using ConsoleManager;

namespace LibraryManagementSystem
{
    internal class ProgramManager
    {
        internal static void RegisterBookM()
        {
            Book book = GetBook();
            string message = Library.AddBook(book);
            OutPutManager.Print(message);
        }

        internal static void RegisterMemberM()
        {
            Member member = GetMember();
            string message = Library.RegisterMember(member);
            OutPutManager.Print(message);
        }
        private static Book GetBook()
        {
            long isbmn = Tools.GetIsbm();
            OutPutManager.Print("Pleas enter title of new book :");
            string? title = Console.ReadLine();
            OutPutManager.Print("Please enter author of new book :");
            string? author = Console.ReadLine();
            Book book = new Book(isbmn, title, author);
            return book;
        }
        private static Member GetMember()
        {
            OutPutManager.Print("Pleas enter name of new member :");
            string? name = Console.ReadLine();
            OutPutManager.Print("Please enter id of new member :");
            int id = InputeManager.RangeInput(0, int.MaxValue);
            Member member = new Member(id, name);
            return member;
        }
        internal static void LoginM()
        {
            OutPutManager.Print("Please enter the ID of the person in question:");
            int id = InputeManager.RangeInput(0, int.MaxValue);
            if (Library.Login(id))
            {
                OutPutManager.Print("""
                    Please select the desired operation:
                    1. Borrow
                    2. Return
                    """);
                byte input = InputeManager.RangeInput<byte>(1, 2);
                if (input == 1)
                    BorrowedBookM(id);
                else ReturnBookM(id);
            }
            else OutPutManager.Print("Member is not exist!!",ConsoleColor.Red);
            
        }

        private static void ReturnBookM(int memberId)
        {
            bool b = Library.PermissionToLendAndReturnBooks(out string message, memberId,false);
            OutPutManager.Print(message, ConsoleColor.Yellow);
            if (b == true)
            {
                OutPutManager.Print("Please enter book's number :");
                int input = InputeManager.RangeInput(1, Library.ListOfBooksForEachPersonRO.Count);
                message = Library.ReturnBook(input, memberId);
                OutPutManager.Print(message);
            }
        }

        private static void BorrowedBookM(int memberId)
        {
            
            bool b = Library.PermissionToLendAndReturnBooks(out string message, memberId,true);
            OutPutManager.Print(message, ConsoleColor.Yellow);
            if (b == true)
            {
                long isbmn = Tools.GetIsbm();
                OutPutManager.Print(Library.BorrowBook(memberId, isbmn));
            }
        }

    }
}
