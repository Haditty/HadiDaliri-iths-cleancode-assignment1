using CrmApp.Data.Interfaces;
using CrmApp.Data.Models.Customers;

namespace CrmApp.Utils;

public static class Helpers
{
    public static bool IsValidEmail(string email)
    {
        return email.Contains("@");
    }

    public static string Money(double v)
    {
        return v + " kr";
    }

    // public static string Money2(double v) { return v.ToString("N2") + " SEK"; }

    public static string Fmt(CustomerBase x)
    {
        string r = x.Name + " (" + x.Company + ")";
        if (x.Type == CustomerType.Vip) r = "** " + r;
        if (x.Type == CustomerType.Premium) r = "* " + r;
        return r;
    }

    public static double OldCalc(double a, int t)
    {
        // gammal prisberäkning, används inte längre
        if (t == 1) return a * 1.25;
        if (t == 2) return a * 1.125;
        return a * 1.05;
    }
}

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
        else
        {
            result = price * 1.25;
        }
        return result;
    }
}
