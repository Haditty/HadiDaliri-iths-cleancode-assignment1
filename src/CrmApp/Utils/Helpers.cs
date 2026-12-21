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
}
