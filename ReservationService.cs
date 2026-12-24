namespace LibraryManagementSystem
{
    internal partial class Library
    {
        private static Dictionary<long, LinkedList<int>> reservationsByIsbn = new Dictionary<long, LinkedList<int>>();
        private static Dictionary<int, List<long>> listOfReservationBookForEachPerson = new Dictionary<int, List<long>>();
        internal static IReadOnlyDictionary<int, List<long>> listOfReservationBookForEachPersonRO
        { get => listOfReservationBookForEachPerson.AsReadOnly(); }

        internal string ReservationBook(int id, long isbn)
        {
            if (books[isbn].IsAvailable == true)
            {
                BorrowBook(id, isbn);
                return $"The book {books[isbn].Title} was available and was lent to {members[id].Name}.";
            }
            else
            {
                if (!ListOfBooksForEachPerson[id].Contains(isbn))
                {
                    if (!reservationsByIsbn[isbn].Contains(id))
                    {
                        members[id].IsReserving = true;
                        listOfReservationBookForEachPerson[id].Add(isbn);
                        reservationsByIsbn[isbn].AddLast(id);
                        LogList.Add(new Logs(members[id], books[isbn], Logs._LogType.ReservationBook));
                        SaveAllData();
                    }
                    else return $"This book has already been reserved for this person. ({members[id].Name} " +
                            $"is number {reservationsByIsbn[isbn].Count} in the queue).";
                }
                else return "This person has already borrowed this book and cannot reserve it again.";

                return $"The book {books[isbn].Title} was reserved for {members[id].Name} ({members[id].Name} " +
                    $"is number {reservationsByIsbn[isbn].Count} in the queue).";
            }
        }


        internal string DereservationBook(int memberId, long isbn)
        {
            reservationsByIsbn[isbn].Remove(memberId);
            listOfReservationBookForEachPerson[memberId].Remove(isbn);
            if (listOfReservationBookForEachPerson[memberId].Count == 0)
                members[memberId].IsReserving = false;
            LogList.Add(new Logs(members[memberId], books[isbn], Logs._LogType.DereservationBook));
            SaveAllData();
            return $"Book {books[isbn].Title} was removed from the list of reserved books {members[memberId].Name}";
        }
    }
}
