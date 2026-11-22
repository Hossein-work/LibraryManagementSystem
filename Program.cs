using ConsoleManager;
using LibraryManagementSystem;

string[] functionList =
{
    "Register member",
    "Borrow book",
    "Show all books"
};
OutPutManager.Welcome();
while (true)
{
    short input = OutPutManager.FunctionList(functionList);
    switch (input)
    {
        case 0:
            break;
        case 1:
            ProgramManager.RegisterMemberM();
            break;
        case 2:
            break;
        case 3:
            break;
        case 4:
            break;
    }


    OutPutManager.Print("Do you continue?");
    string? DYC = Console.ReadLine();
    if (DYC?.ToLower() == "no")
        return;
}