using Microsoft.VisualBasic;

namespace ContactManager;

public class Menu
{
    const string MenuPrompt = @"
        1. Add Contact
        2. View All Contact
        3. Search Contact
        4. Update Contact
        5. Delete Contact
        0. Exit
    ";

    ContactManagerService managerService = new ContactManagerService();

    public void MenuSwitcher()
    {
        while (true)
        {
            Console.WriteLine(MenuPrompt);
            Console.Write("Enter your choice (0 - 5): ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input! Please enter a valid number choice.");
                continue;
            }

            switch (choice)
            {
                case 0:
                    Environment.Exit(0);
                    break;
                case 1:
                    managerService.CreateContact();
                    break;
                case 2:
                    managerService.ViewContacts();
                    break;
                case 3:
                    managerService.SearchContact2();
                    break;
                case 4:
                    Console.WriteLine("Update Contact");
                    break;
                case 5:
                    Console.WriteLine("Delete Contact");
                    break;
                default:
                    Console.WriteLine("Invalid choice input! Please try again.");
                    break;
            }

            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }
    }
}
