using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppBankManagementSystem.Service
{
    public interface IBankOperations
    {
        void AddCustomer();
        void UpdateCustomer();
        void DeleteCustomer();
        void DisplayAllCustomers();
        void DisplayCustomerByAccountNo();
    }
}
