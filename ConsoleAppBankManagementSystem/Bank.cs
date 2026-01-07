using ConsoleAppBankManagementSystem.Model;
using System.Xml.Serialization;

namespace ConsoleAppBankManagementSystem
{
    internal class Bank
    {
        static void Main(string[] args)
        {
            int choice;
            BankManagement bank = new BankManagement();
            do
            {
                //These menus are shown in the display
                Console.WriteLine("-------- BANK MANAGEMENT SYSTEM-----------");
                Console.WriteLine("1. Adding New Customer");
                Console.WriteLine("2. Updating Customer Details");
                Console.WriteLine("3. Deleting a Customer");
                Console.WriteLine("4. Display All Customers");
                Console.WriteLine("5. Display Specific Customer");
                Console.WriteLine("6. Exit");

                //taking the input choice from the user 
                Console.Write("Enter your choice: ");
                 choice = int.Parse(Console.ReadLine());

                //with respect to choice entered by the user move to respective functionaliity
                switch (choice)
                {
                    case 1:
                        bank.AddCustomer();
                        break;

                    case 2:
                        bank.UpdateCustomer();
                        break;

                    case 3:
                        bank. DeleteCustomer();
                        break;

                    case 4:
                        bank.DisplayAllCustomers();
                        break;

                    case 5:
                        bank.DisplayCustomerByAccountNo();
                       break;

                    default:
                        
                        Console.WriteLine("Invalid choice");
                        break;

                }

            } while (choice != 6);
        }
    }
}
