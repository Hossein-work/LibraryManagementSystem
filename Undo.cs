namespace LibraryManagementSystem
{
    internal partial class Library
    {
        internal static string UndoLastAction()
        {
            string message = string.Empty;
            if (LogList.Count > 0)
            {
                Logs instancLog = LogList[LogList.Count - 1];
                switch (LogList.Last().LogType)
                {
                    case Logs._LogType.BorrowLog:
                        UndoBorrowing(instancLog);
                        break;
                    case Logs._LogType.ReturnLog:
                        UndoReturning(instancLog);
                        break;
                    case Logs._LogType.AutomaticLending:
                        UndoAutoLenting(LogList[LogList.Count - 1]);
                        LogList.RemoveAt(LogList.Count - 1);
                        UndoBorrowing(LogList[LogList.Count - 1]);
                        LogList.RemoveAt(LogList.Count - 1);
                        break;
                    case Logs._LogType.ReservationBook:
                        UndoReservation(instancLog);
                        break;
                    case Logs._LogType.DereservationBook:
                        UndoDereservation(instancLog);
                        break;
                }
                SaveAllData();
                LogList.RemoveAt(LogList.Count - 1);
            }
            else message = "No operation has been performed.";
            return message;
        }
        private static string UndoBorrowing(Logs log)
        {
            int id = log.Member.Id;
            long isbn = log.Book.Isbmn;

            ListOfBooksForEachPerson[id].Remove(log.Book.Isbmn);
            if (ListOfBooksForEachPerson[log.Member.Id].Count == 0)
                log.Member.BorrowedBook = false;

            borrowedIsbns.Remove(isbn);
            log.Book.DefaultValue();
            return "";
        }
        private static string UndoReturning(Logs log)
        {
            long isbn = log.Book.Isbmn;
            int id = log.Member.Id;

            ListOfBooksForEachPerson[id].Add(isbn);
            members[log.Member.Id].BorrowedBook = true;
            borrowedIsbns.Add(isbn);
            books[isbn].SetValue(false, log.Member);
            return "";
        }
        private static string UndoAutoLenting(Logs log)
        {
            long isbn = log.Book.Isbmn;
            int id = log.Member.Id;
            reservationsByIsbn[isbn].AddLast(id);
            listOfReservationBookForEachPerson[id].Add(isbn);
            return "";
        }
        private static string UndoReservation(Logs log)
        {
            long isbn = log.Book.Isbmn;
            int id = log.Member.Id;

            listOfReservationBookForEachPerson[id].Remove(isbn);
            reservationsByIsbn[isbn].Remove(id);
            if (listOfReservationBookForEachPerson[id].Count == 0)
                members[id].bookedBook = false;
            return "";
        }
        private static string UndoDereservation(Logs log)
        {
            long isbn = log.Book.Isbmn;
            int id = log.Member.Id;

            reservationsByIsbn[isbn].AddLast(id);
            listOfReservationBookForEachPerson[id].Add(isbn);
            members[id].bookedBook = true;
            return "";
        }
    }
}
