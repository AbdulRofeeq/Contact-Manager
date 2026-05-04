namespace ContactManager;

public class ContactManagerService
{
    public readonly List<Contact> contacts;

    public ContactManagerService()
    {
        contacts = [];
    }

    public void ViewContacts()
    {
        if (!contacts.Any())
        {
            Console.WriteLine("No records yet!");
        }

        foreach (var contact in contacts)
        {
            Console.WriteLine($"Name: {contact.Name}\tPhone Number: {contact.PhoneNumber}");
        }
    }

    public void CreateContact()
    {
        Console.WriteLine("Add New Contact");

        Console.Write("Enter contact name: ");
        string name = Console.ReadLine()!;

        Console.Write("Enter contact phone: ");
        string phone = Console.ReadLine()!;

        Contact contact = new()
        {
            Name = name,
            PhoneNumber = phone
        };

        var duplicatePhoneExists = contacts.Find(c => c.PhoneNumber == phone);

        if (duplicatePhoneExists is not null)
        {
            Console.WriteLine($"{phone} already exist!");
            return;
        }

        contacts.Add(contact);
        Console.WriteLine("Contact added successfully!");
    }

    public void SearchContact()
    {
        Console.Write("Enter contact name: ");
        string name = Console.ReadLine()!;

        bool found = false;

        foreach (var contact in contacts)
        {
            if (contact.Name.ToLower() == name.ToLower())
            {
                Console.WriteLine("Contact Found:");
                Console.WriteLine($"Name: {contact.Name}");
                Console.WriteLine($"Phone: {contact.PhoneNumber}");
                found = true;
                break;
            }
        }

        if (found == false)
        {
            Console.WriteLine($"{name} was not found in contact list.");
        }
    }

    public static Contact FindContact(List<Contact> contacts)
    {
        Console.Write("Search name: ");
        string input = Console.ReadLine()!;

        Contact result = null!;

        foreach (var c in contacts)
        {
            if (c.Name != null && c.Name.ToLower() == input.ToLower())
            {
                result = c;
                break;
            }
        }

        if (result != null)
        {
            Console.WriteLine("\nContact found:");
            Console.WriteLine("Name: " + result.Name);
            Console.WriteLine("Phone: " + result.PhoneNumber);
        }
        else
        {
            Console.WriteLine("\nNo match found for " + input);
        }

        return result!;
    }

    public void SearchContact2()
    {
        Console.Write("Enter name or phone number to search: ");
        string searchTerm = Console.ReadLine()!;

        var matchingContacts = contacts
        .Where(c => c.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
            || c.PhoneNumber.Contains(searchTerm))
        .ToList();

        if (!matchingContacts.Any())
        {
            Console.WriteLine("No matching contact found!");
            return;
        }

        foreach (var contact in matchingContacts)
        {
            Console.WriteLine($"Name: {contact.Name}\tPhone Number: {contact.PhoneNumber}");
        }
    }

    public void UpdateContact()
    {
        Console.Write("Enter name of phone contact you want to update: ");
        string nameToUpdate = Console.ReadLine()!;

        var contact = contacts.FirstOrDefault(c => c.Name.Equals(nameToUpdate, StringComparison.OrdinalIgnoreCase));

        if (contact is null)
        {
            Console.WriteLine("Contact does not exist!");
            return;
        }

        Console.WriteLine($"Current Name: {contact.Name}");
        Console.WriteLine($"Current Phone Number: {contact.PhoneNumber}");

        Console.Write("Update contact name (Leave blank to keep current): ");
        string newName = Console.ReadLine()!;

        if (!string.IsNullOrWhiteSpace(newName)) //CRUD - Create, Read, Update, Delete
        {
            contact.Name = newName;
        }

        Console.Write("Update contact phone (Leave blank to keep current): ");
        string newPhone = Console.ReadLine()!;

        if (!string.IsNullOrWhiteSpace(newPhone))
        {
            if (contacts.Any(c => c != contact && c.PhoneNumber == newPhone))
            {
                Console.WriteLine($"Contact with '{newPhone}' already exist for another contact. Update aborted!");

                return;
            }
            contact.PhoneNumber = newPhone;
        }

        Console.WriteLine("Contact updated successfully!");
    }

    public void DeleteContact()
    {
        Console.Write("Enter phone contact you want to delete: ");
        string phoneToDelete = Console.ReadLine()!;

        var contact = contacts.FirstOrDefault(c => c.PhoneNumber.Equals(phoneToDelete, StringComparison.OrdinalIgnoreCase));

        if (contact is null)
        {
            Console.WriteLine("Contact does not exist!");
            return;
        }

        Console.WriteLine($"Current Name: {contact.Name}");
        Console.WriteLine($"Current Phone Number: {contact.PhoneNumber}");

        contacts.Remove(contact);
        Console.WriteLine("Contact deleted successfully!");
    }
}