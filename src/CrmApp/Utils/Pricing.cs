using CrmApp.Data.Interfaces;
using CrmApp.Data.Models.Customers;

namespace CrmApp.Utils;

public static class Pricing
{
    public static double Calc(CustomerType type, double price)
    {
        return type switch
        {
            CustomerType.Standard => price * 1.25,
            CustomerType.Premium => (price - price * 0.1) * 1.25,
            CustomerType.Vip => price * 1.25 - price * 0.2,
            CustomerType.Pro => (price - price * 0.05) * 1.25,
            _ => price * 1.25
        };
    }
}
