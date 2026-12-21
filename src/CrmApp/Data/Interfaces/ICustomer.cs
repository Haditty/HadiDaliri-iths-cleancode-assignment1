using CrmApp.Data.Models.Customers;

namespace CrmApp.Data.Interfaces
{
    public interface ICustomer
    {
        int Id { get; }
        string Name { get; set; }
        string Email { get; set; }
        string Company { get; set; }
        CustomerType Type { get; }
        CustomerStatus Status { get; set; }
        double DealValue { get; set; }
        void Archive();
    }
}
