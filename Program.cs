using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Contact
{
    public string Name{get;set;}="";
    public string Phone{get;set;}="";
    public string Email{get;set;}="";
}
class Program
    {
    static List<Contact> contacts = new List<Contact>();
    static void Main()
    {
        if (File.Exists("contacts.json"))
        {
            string json = File.ReadAllText("contacts.json");
            contacts = JsonSerializer.Deserialize<List<Contact>>(json) ?? new List<Contact>();       
        } 
        while (true)
        {
            Console.WriteLine("---------------------------Phonebook--------------------------------");
            Console.WriteLine("\n1.Add New contact.\n2.View contacts.\n3.Search contact.\n4.Edit contact.\n5.Delete contact.\n6.Exit");
            Console.WriteLine("Enter your choice[1,2,3,4,5,6]------------");
            int choice=int.Parse(Console.ReadLine());
            switch (choice)
            {
                case 1: AddContact();break;
                case 2: Viewcontacts();break;
                case 3: searchcontact();break;
                case 4: EditContact();break;
                case 5: DeleteContact();break;
                case 6: 
                    SaveContacts();Console.WriteLine("Saving and Exiting-------------");
                    return;
                default: 
                    Console.WriteLine("Invalid choice");
                    break;
            }
        }
    }
        static void AddContact()
        {
            Contact c=new Contact();
            Console.WriteLine("Enter the Name:");
            c.Name=Console.ReadLine();
            Console.WriteLine("Enter the Phone Number:");
            c.Phone=Console.ReadLine();
            Console.WriteLine("Enter the EmailID");
            c.Email=Console.ReadLine();
            contacts.Add(c);
        }
        static void Viewcontacts()
        {   
            Console.WriteLine("|          Name         |   Phone Number   |            Email ID           |");
            foreach (var c in contacts)
            {
            Console.WriteLine($"|      {c.Name}        |    {c.Phone}     |           {c.Email}           |");
            }
            
        }   
        static void searchcontact()
        {
            
            {
            Console.WriteLine("1.Search By Name.\n2.Search By Phone Number");
            int ch=int.Parse(Console.ReadLine());
            switch(ch)
            {
            case 1:  
                Console.Write("Enter name to search: ");
                string name = Console.ReadLine();

                var result = contacts.Find(c => c.Name.ToLower().Contains(name.ToLower()));

                if (result != null)
                    Console.WriteLine($"|  {result.Name}   |   {result.Phone}   |   {result.Email}   |");
                else
                    Console.WriteLine("Contact not found.");
                break;
            case 2:
                Console.WriteLine("Enter Phone Number to search: ");
                string pn=Console.ReadLine();
                var resultp =contacts.Find(c=> c.Phone.Contains(pn));
                if (resultp !=null)
                    Console.WriteLine($"|  {resultp.Name}  |  {resultp.Phone}   |   {resultp.Email}  |");
                    
                else 
                    Console.WriteLine("Contact not found.......");
                break;
            default:
                Console.WriteLine("Invalid choice");
                break;
            }
            }
        }
        static void EditContact()
        {
            Console.Write("Enter name to edit: ");
            string name = Console.ReadLine();

            var contact = contacts.Find(c => c.Name.ToLower() == name.ToLower());

            if (contact != null)
            {
                Console.Write("New Phone: ");
                contact.Phone = Console.ReadLine();

                Console.Write("New Email: ");
                contact.Email = Console.ReadLine();
            }
            else
            {
                Console.WriteLine("Contact not found.");
            }
        }
        static void DeleteContact()
        {
            Console.Write("Enter name to delete: ");
            string name = Console.ReadLine();

            var contact = contacts.Find(c => c.Name.ToLower() == name.ToLower());

            if (contact != null)
            {
                contacts.Remove(contact);
                Console.WriteLine("Deleted successfully.");
            }
            else
            {
                Console.WriteLine("Contact not found.");
            }
        }
        static void SaveContacts()
    {
        File.WriteAllText("contacts.json",
            JsonSerializer.Serialize(contacts));
    }
    
    }
