namespace LibraryManagementSystem
{
    internal partial class Library
    {
        private static Dictionary<int, Member> members = new Dictionary<int, Member>();
        internal static IReadOnlyDictionary<int, Member> MembersRO { get => members; }
       
        private static Dictionary<int, List<long>> ListOfBooksForEachPerson =
        new Dictionary<int, List<long>>();
        internal static IReadOnlyDictionary<int, List<long>> ListOfBooksForEachPersonRO
        { get => ListOfBooksForEachPerson.AsReadOnly(); }
        internal string RegisterMember(Member member)
        {
            if (members.ContainsKey(member.Id))
                return " The id is exist";
            else
            {
                members.Add(member.Id, member);
                ListOfBooksForEachPerson.Add(member.Id, new List<long>());
                listOfReservationBookForEachPerson.Add(member.Id, new List<long>());
                SaveSystem.SaveData("members", members);
                return "Operation was succesfully!!";
            }
        }
        internal bool Login(int memberId)
        {
            if (!IsMemberExist(memberId))
            {
                return false;
            }
            return true;
        }

    }
}
