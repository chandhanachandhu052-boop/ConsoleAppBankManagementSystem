using ConsoleAppBankManagementSystem.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ConsoleAppBankManagementSystem.Model
{
    public class BankManagement : IBankOperations


    {

        // List to store all customers
        private List<Customer> customers = new List<Customer>();

        // 1.ADD CUSTOMER
        public void AddCustomer()
        {
            //creating an obj of customer class
            Customer customer = new Customer();
            //created Random object to generate random numbers.
            Random random = new Random();

            // Customer Name

            //getting the name input from the user and checking the validation is it empty or not
            Console.Write("Enter the customer name: ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
                Console.WriteLine(" Customer Name is not be empty.");
            customer.CustomerName = name;

            // Account Type (Savings/Current)
            //getting the account type input from the user
            Console.Write("Enter Account Type (Savings/Current): ");
            customer.AccountType = Console.ReadLine();

            // Minimum Balance

            //getting the minbalance input from the user and checking the validation 
            Console.Write("Enter Minimum Balance: ");
            double minBalance = Convert.ToDouble(Console.ReadLine());
            if (minBalance < 0)
                Console.WriteLine(" Minimum Balance cannot be negative.");
            customer.MinBalance = minBalance;

            // Balance
            //getting the balance input from the user 
            Console.Write("Enter Balance: ");
            double balance = Convert.ToDouble(Console.ReadLine());
            if (balance < customer.MinBalance)
                Console.WriteLine(" Balance cannot be less than Minimum Balance ");
            customer.Balance = balance;

            // Mobile Number
            //getting the mob number  input from the user and validating is it  10 digit or not
            Console.Write("Enter Mobile Number (10 digits): ");
            string mobile = Console.ReadLine();
            if (mobile.Length != 10)
            {
                Console.WriteLine(" Mobile Number should be 10 digits. ");
                mobile = "";
            }
            customer.MobileNumber = mobile;

            // Email Id
            //getting the emailid  input from the user 
            Console.Write("Enter Email Id: ");
            string email = Console.ReadLine();
            if (!string.IsNullOrEmpty(email) && email.Contains("@") && email.Contains("."))
            {
                customer.EmailId = email;
            }
            else
            {
                Console.WriteLine(" Invalid email Id");
                customer.EmailId = "";
            }

            // by using random number generte number btwn this range
            customer.AtmPin = random.Next(1000, 10000);

            // by using random number generte account number btwn this range
            customer.AccountNo = random.Next(100000000, 1000000000);

            // Adding to list
            customers.Add(customer);

            Console.WriteLine("Customer added successfully!");
            customer.Display();
           
        }
        // DELETING THE CUSTOMER
        public void DeleteCustomer()
        {
            Console.Write("Enter Account Number: ");
            long accNo = Convert.ToInt64(Console.ReadLine());

            bool found = false;

            //loooping through each customer in list
            for (int i = 0; i < customers.Count; i++)
            {
                //checking is account number match
                if (customers[i].AccountNo == accNo)
                {
                    customers[i].IsActive = false;   // deactivate
                    found = true;
                    break;
                }
            }
            //condition
            if (!found)
            {
                Console.WriteLine("Account number not found..!!!");
            }
            else
            {
                Console.WriteLine("Customer account deactivated successfully!");
            }

        }


        //DISPLAYING ALL CUSTOMER DETAILS
        public void DisplayAllCustomers()
        {
            //how many customer objects are in the list.
            if (customers.Count == 0)
            {
                Console.WriteLine("No customers found.");
                return;
            }
            //traversing through each customer
            foreach (Customer customer in customers)
            {
                customer.Display();
                Console.WriteLine("--------------------------");
            }
        }

        //DISPLAYING SPECIFIC ACCOUNT NO
        public void DisplayCustomerByAccountNo()
        {
            //getting account number to display
            Console.Write("Enter Account Number: ");
            long accNo = Convert.ToInt64(Console.ReadLine());

            //Initializes a boolean flag called found.
            bool found = false;
            //loop through each customer
            for (int i = 0; i < customers.Count; i++)
            {
                if (customers[i].AccountNo == accNo)
                {
                    //calls the Display() method of the matched customer
                    customers[i].Display();
                    found = true;
                    break; // exit loop once found
                }
            }

            if (!found)
                Console.WriteLine("Customer not found!");
        }

        //UPDATING THE CUSTOMER
        public void UpdateCustomer()
        {
            Console.Write("Enter Account Number to update: ");
            long accNo = Convert.ToInt64(Console.ReadLine());

            //initializing
            bool found = false;
            //for loop that goes through each customer in the list
            for (int i = 0; i < customers.Count; i++)
            {
                //checking condition  current customers AccountNo matches the account number entered by the user.
                if (customers[i].AccountNo == accNo)
                {
                    found = true;

                    // Update Mobile Number

                    Console.Write("Enter new Mobile Number (10 digits): ");
                    string mobile = Console.ReadLine();
                    if (mobile.Length != 10)
                        Console.WriteLine("Mobile Number should be 10 digits. Leaving unchanged.");
                    else
                        customers[i].MobileNumber = mobile;

                    // Update Email
                    Console.Write("Enter new Email Id: ");
                    string email = Console.ReadLine();
                    if (!string.IsNullOrEmpty(email) && email.Contains("@") && email.Contains("."))
                        customers[i].EmailId = email;
                    else
                        Console.WriteLine("Invalid Email Id. Leaving unchanged.");

                    Console.WriteLine("Customer details updated successfully!");
                    customers[i].Display();
                    break;
                }
            }

            if (!found)
                Console.WriteLine("Customer not found!");
        }
    }
}
