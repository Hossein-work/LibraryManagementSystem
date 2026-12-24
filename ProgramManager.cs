using ConsoleManager;
using System.ComponentModel.Design;

namespace LibraryManagementSystem
{
    internal class ProgramManager
    {
        internal static void RegisterBookM()
        {
            Book? book = GetBook();
            string message = string.Empty;
            if (book == null)
                message = "Book is exist!";
            else
                message = Program.Library.AddBook(book);

            OutPutManager.Print(message, ConsoleColor.Yellow);
        }

        internal static void RegisterMemberM()
        {
            Member? member = GetMember();
            string message = string.Empty;
            if (member == null)
                message = "Member is exist!";
            else
                message = Program.Library.RegisterMember(member);

            OutPutManager.Print(message, ConsoleColor.Yellow);
        }
        private static Book? GetBook()
        {
            long isbn = Tools.GetIsbm();
            if (Program.Library.IsBookExist(isbn))
                return null;
            else
            {
                OutPutManager.Print("Pleas enter title of new book :");
                string? title = Console.ReadLine();
                OutPutManager.Print("Please enter author of new book :");
                string? author = Console.ReadLine();
                Book book = new Book(isbn, title, author);
                return book;
            }
        }
        private static Member? GetMember()
        {
            OutPutManager.Print("Please enter id of new member :");
            int id = InputeManager.RangeInput(0, int.MaxValue);
            if (Program.Library.IsMemberExist(id))
                return null;
            else
            {
                OutPutManager.Print("Pleas enter name of new member :");
                string? name = Console.ReadLine();
                Member member = new Member(id, name);
                return member;
            }
        }
        internal static void LoginM()
        {
            OutPutManager.Print("Please enter the ID of the person in question:");
            int id = InputeManager.RangeInput(0, int.MaxValue);
            if (Program.Library.Login(id))
            {
                PermittedActivities(id);
            }
            else OutPutManager.Print("Member is not exist!!", ConsoleColor.Red);
        }

        private static void PermittedActivities(int id)
        {
            OutPutManager.Print($"""
            Please select the desired operation:
            1. Borrowing and Returning
            2. Reservation And Dereservation
            3. Exit
            """);
            byte input = InputeManager.RangeInput<byte>(1, 3);
            if (input == 1)
                BorrowingAndReturning(id);
            else if (input == 2)
                ReservationAndDereservation(id);
            else return;
        }

        private static void ReservationAndDereservation(int id)
        {
            bool Isbooked = Program.Library.IsbookedBookPerson(id);
            OutPutManager.Print(Library.MembersRO[id].Name, ConsoleColor.Yellow);
            if (Isbooked)
            {
                string message = Program.Library.ShowReservedBooks(id);
                OutPutManager.Print("This person's reserved book list is : \n" + message, ConsoleColor.Yellow);
            }
            else OutPutManager.Print("This person has not reserved a book.", ConsoleColor.Yellow);

            string c = !Isbooked ? "(This option is not available.)" : "";
            OutPutManager.Print($"""
                Please select the desired operation:
                1. Reservation
                2. Dereservation {c}
                3. Exit
                """);
            Exit.Funcs.Push(PermittedActivities);
            byte input = InputeManager.RangeInput<byte>(1, 3);
            if (input == 1)
                ReservationBookM(id);
            else if (input == 2)
            {
                if (Isbooked)
                    DereservationBookM(id);
                else
                    OutPutManager.Print("This person has not reserved any books.", ConsoleColor.Red);
            }
            else Exit.ExitOperation(id);
        }

        private static void ReservationBookM(int id)
        {
            long isbn = Tools.GetIsbm();
            OutPutManager.Print(Program.Library.ReservationBook(id, isbn));
            ReservationAndDereservation(id);
        }
        private static void DereservationBookM(int memberId)
        {
            string message = string.Empty;
            OutPutManager.Print("Please enter book's number :");
            int input = InputeManager.RangeInput(1, Library.listOfReservationBookForEachPersonRO[memberId].Count);
            long isbn = Library.listOfReservationBookForEachPersonRO[memberId][input - 1];
            message = Program.Library.DereservationBook(memberId, isbn);
            OutPutManager.Print(message);
            ReservationAndDereservation(memberId);
        }


        private static void BorrowingAndReturning(int id)
        {
            bool IsBorrowed = Program.Library.IsBorrowedBookPerson(id);
            OutPutManager.Print(Library.MembersRO[id].Name, ConsoleColor.Yellow);
            if (IsBorrowed)
            {
                string message = Program.Library.ShowPersonBooks(id);
                OutPutManager.Print("This person's book list is : \n" + message, ConsoleColor.Yellow);
            }
            else OutPutManager.Print("This person has not borrowed a book.", ConsoleColor.Yellow);

            string c = !IsBorrowed ? "(This option is not available.)" : "";
            OutPutManager.Print($"""
                Please select the desired operation:
                1. Borrow
                2. Return {c}
                3. Exit
                """);
            Exit.Funcs.Push(PermittedActivities);
            byte input = InputeManager.RangeInput<byte>(1, 3);
            if (input == 1)
                BorrowedBookM(id);
            else if (input == 2)
            {
                if (IsBorrowed)
                    ReturnBookM(id);
                else
                    OutPutManager.Print("This person has not borrowed a book.", ConsoleColor.Red);
            }
            else Exit.ExitOperation(id);
        }
        private static void ReturnBookM(int memberId)
        {
            string message = string.Empty;
            OutPutManager.Print("Please enter book's number :");
            int input = InputeManager.RangeInput(1, Library.ListOfBooksForEachPersonRO[memberId].Count);
            message = Program.Library.ReturnBook(input, memberId, true);
            OutPutManager.Print(message);
            BorrowingAndReturning(memberId);
        }

        private static void BorrowedBookM(int memberId)
        {
            long isbn = Tools.GetIsbm();
            OutPutManager.Print(Program.Library.BorrowBook(memberId, isbn));
            BorrowingAndReturning(memberId);
        }

        internal static void ShowAllMemberM()
        {
            string message = Program.Library.ShowAllMember();
            OutPutManager.Print(message, ConsoleColor.Yellow);
        }
        internal static void ShowAllBooksM()
        {
            string message = Program.Library.ShowAllBooks();
            OutPutManager.Print(message, ConsoleColor.Yellow);
        }

        internal static void UndoLastActionM()
        {
            string message = Program.Library.UndoLastAction();
            OutPutManager.Print(message, ConsoleColor.Yellow);
        }
    }
}
