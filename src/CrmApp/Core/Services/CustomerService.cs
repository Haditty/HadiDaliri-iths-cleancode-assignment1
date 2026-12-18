using CrmApp.Core.Interfaces;
using CrmApp.Data.Factory;
using CrmApp.Data.Interfaces;
using CrmApp.Data.Models.Customers;
using CrmApp.Data.Storage;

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

        public void Update(ICustomer c)
        {
            var old = GetById(c.Id);
            if (old == null) return;
            if (c.Email.Contains("@") == false)
                throw new InvalidOperationException("Ogiltig e-post");
            if (c.Name == "")
                throw new InvalidOperationException("Namn saknas");
            old.Name = c.Name;
            old.Email = c.Email;
            old.Company = c.Company;
            old.DealValue = c.DealValue;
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
