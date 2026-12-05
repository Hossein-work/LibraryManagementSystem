using ConsoleManager;
using LibraryManagementSystem;

string[] functionList =
{
    "Register a book ",
    "Register a member ",
    "Show all members ",
    "Deposit a book",
    "Show All books",
};
Library.LoadAllData();
OutPutManager.Welcome();
while (true)
{
    short input = OutPutManager.FunctionList(functionList);
    switch (input)
    {
        case 0:
            break;
        case 1:
            ProgramManager.RegisterBookM();
            break;
        case 2:
            ProgramManager.RegisterMemberM();
            break;
        case 3:
            ProgramManager.ShowAllMemberM();
            break;
        case 4:
            ProgramManager.LoginM();
            break;
        case 5:
            ProgramManager.ShowAllBooksM();
            break;
    }


    OutPutManager.Print("Do you continue?");
    string? DYC = Console.ReadLine();
    if (DYC?.ToLower() == "no")
    {
        Library.SaveAllData();
        return;
    }
}