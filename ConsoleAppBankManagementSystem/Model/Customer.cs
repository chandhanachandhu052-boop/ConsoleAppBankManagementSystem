using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppBankManagementSystem.Model
{
    public class Customer
    {
        //instance variable decorated with properties
        public long AccountNo { get; set; }
        public string CustomerName { get; set; }
        public string AccountType { get; set; }
        public double Balance { get; set; }
        public double MinBalance { get; set; }
        public string MobileNumber { get; set; }

        public string EmailId { get; set; }
        public int AtmPin { get; set; }

        public bool IsActive { get; set; } = true;

        //default coonstructor
        public Customer()
        {
            
        }

        //parameterized constructor
        public Customer(long accountNo, string customerName, string accountType, double balance, double minBalance, 
            string mobileNumber, string emailId, int atmPin)
        {
            AccountNo = accountNo;
            CustomerName = customerName;
            AccountType = accountType;
            Balance = balance;
            MinBalance = minBalance;
            MobileNumber = mobileNumber;
            EmailId = emailId;
            AtmPin = atmPin;
        }

        //Displayinng customer details

        public void Display()
        {
            Console.WriteLine("----CUSTOMER DETAILS-----------");
            Console.WriteLine($"Customer Account No      : {AccountNo}");
            Console.WriteLine($"Customer Name            : {CustomerName}");
            Console.WriteLine($"Account Type    : {AccountType}");
            Console.WriteLine($"Balance         : {Balance}");
           
        }





    }
}
