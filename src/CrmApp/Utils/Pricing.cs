using CrmApp.Data.Interfaces;
using CrmApp.Data.Models.Customers;

namespace CrmApp.Utils;

public static class Pricing
{
    public static double Calc(ICustomer c, double price)
    {
        double result;
        if (c.Type == CustomerType.Standard)
        {
            result = price * 1.25;
        }
        else if (c.Type == CustomerType.Premium)
        {
            result = (price - price * 0.1) * 1.25;
        }
        else if (c.Type == CustomerType.Vip)
        {
            result = price * 1.25 - price * 0.2;
        }
        else if (c.Type == CustomerType.Pro)
        {
            result = (price - price * 0.05) * 1.25;
        }
        else
        {
            result = price * 1.25;
        }
        return result;
    }
}
