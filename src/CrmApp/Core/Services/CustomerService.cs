using CrmApp.Core.Interfaces;
using CrmApp.Data.Factory;
using CrmApp.Data.Interfaces;
using CrmApp.Data.Models.Customers;
using CrmApp.Data.Storage;
using CrmApp.Utils;

namespace CrmApp.Core.Services
{
    public class CustomerService : ICustomerService
    {
        public List<ICustomer> GetAll() =>
            Store.Customers;

        public ICustomer? GetById(int id) =>
            Store.Customers.FirstOrDefault(c => c.Id == id);

        public void Add(string name, string email, string company = "", CustomerType type = CustomerType.Standard, CustomerStatus status = CustomerStatus.Lead, double dealValue = 0)
        {
            if (Store.Customers.Any(x => x.Email == email))
                throw new InvalidOperationException("E-post finns redan");

            var id = Store.Customers.LastOrDefault()?.Id + 1 ?? 1;
            ICustomer customer = CustomerFactory.Create(id, type, name, email, company, status, dealValue);

            Store.Customers.Add(customer);
        }

        public void Update(ICustomer customer)
        {
            if (!Helpers.IsValidEmail(customer.Email))
                throw new InvalidOperationException("Ogiltig e-post");

            if (customer.Name == "")
                throw new InvalidOperationException("Namn saknas");

            var existingCustomer = GetById(customer.Id);
            if (existingCustomer == null)
                return;

            existingCustomer.Name = customer.Name;
            existingCustomer.Email = customer.Email;
            existingCustomer.Company = customer.Company;
            existingCustomer.DealValue = customer.DealValue;
        }

        public void Delete(int id)
        {
            Store.Customers.RemoveAll(c => c.Id == id);
        }

        public void Archive(int id)
        {
            GetById(id)?.Archive();
        }

        public List<ICustomer> Search(string q) =>
            Store.Customers
                .Where(c => c.Name.ToLower().Contains(q.ToLower()) || c.Company.ToLower().Contains(q.ToLower()))
                .ToList();
    }
}
