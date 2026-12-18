using CrmApp.Data.Models.Customers;
using System.Text.RegularExpressions;

namespace CrmApp.Utils;

public static class Helpers
{
    public static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        return Regex.IsMatch(email, pattern);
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
