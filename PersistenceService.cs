namespace LibraryManagementSystem
{
    internal partial class Library
    {
        internal void SaveAllData()
        {
            SaveSystem.SaveData("books", books);
            SaveSystem.SaveData("ListOfBooksForEachPerson", ListOfBooksForEachPerson);
            SaveSystem.SaveData("members", members);
            SaveSystem.SaveData("borrowedIsbns", borrowedIsbns);
            SaveSystem.SaveData("reservationsByIsbn", reservationsByIsbn);
            SaveSystem.SaveData("listOfReservationBookForEachPerson", listOfReservationBookForEachPerson);
        }
        internal void LoadAllData()
        {
            SaveSystem.LoadData("books", ref books);
            SaveSystem.LoadData("ListOfBooksForEachPerson", ref ListOfBooksForEachPerson);
            SaveSystem.LoadData("members", ref members);
            SaveSystem.LoadData("borrowedIsbns", ref borrowedIsbns);
            SaveSystem.LoadData("reservationsByIsbn", ref reservationsByIsbn);
            SaveSystem.LoadData("listOfReservationBookForEachPerson", ref listOfReservationBookForEachPerson);
        }
    }
}
