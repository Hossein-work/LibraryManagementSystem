using ConsoleManager;

namespace LibraryManagementSystem
{
    internal class ProgramManager
    {
   
        internal static void RegisterMemberM()
        {
            OutPutManager.Print("Pleas enter name of new member :");
            string name = Console.ReadLine();
            OutPutManager.Print("Please enter id of new member :");
            int id = InputeManager.RangeInput(0, int.MaxValue);
            Member member = new Member(id,name);
            string message = Library.RegisterMember(member);
            OutPutManager.Print(message);
        }
    }
}
