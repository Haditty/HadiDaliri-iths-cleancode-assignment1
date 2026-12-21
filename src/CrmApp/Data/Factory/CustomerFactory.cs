using CrmApp.Data.Interfaces;
using CrmApp.Data.Models.Customers;

namespace CrmApp.Data.Factory
{
    public static class CustomerFactory
    {
        public static ICustomer Create (int id, CustomerType type, string name, string email, string company, CustomerStatus status, double dealValue)
        {
            return type switch
            {
                CustomerType.Premium => new PremiumCustomer (id)
                {
                    Name = name,
                    Email = email,
                    Company = company,
                    Status = CustomerStatus.Lead,
                    DealValue = dealValue
                },
                CustomerType.Vip => new VipCustomer(id)
                {
                    Name = name,
                    Email = email,
                    Company = company,
                    Status = CustomerStatus.Lead,
                    DealValue = dealValue
                },
                CustomerType.Pro => new ProCustomer(id)
                {
                    Name = name,
                    Email = email,
                    Company = company,
                    Status = CustomerStatus.Lead,
                    DealValue = dealValue
                },
                _ => new StandardCustomer(id)
                {
                    Name = name,
                    Email = email,
                    Company = company,
                    Status = CustomerStatus.Lead,
                    DealValue = dealValue
                }
            };
        }
    }
}
