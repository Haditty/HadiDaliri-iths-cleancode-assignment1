using CrmApp.Data.Interfaces;
using CrmApp.Data.Models.Customers;

namespace CrmApp.Core.Interfaces
{
    public interface ICustomerService
    {
        List<ICustomer> GetAll();
        ICustomer? GetById(int id);
        void Add(string name, string email, string company = "", CustomerType type = CustomerType.Standard, CustomerStatus status = CustomerStatus.Lead, double dealValue = 0);
        void Update(ICustomer c);
        void Delete(int id);
        void Archive(int id);
        List<ICustomer> Search(string q);
    }
}
