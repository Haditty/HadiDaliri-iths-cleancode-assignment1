using CrmApp.Core.Interfaces;
using CrmApp.Data.Models.Customers;
using CrmApp.Data.Storage;

namespace CrmApp.Core.Services;

public class CrmService : ICrmService
{
    public double GetTotalValue() =>
        Store.Customers.Sum(c => c.DealValue);

    public void SendWelcomeMail(string email, string name)
    {
        Console.WriteLine($"Skickar mejl till { email } : Välkommen {name}");
    }

    public string Stats()
    {
        int activeCustomers = 0, leadCustomers = 0, lostCustomers = 0;
        double activeCustomerValues = 0, leadCustomerValues = 0, lostCustomerValues = 0;
        string stats = string.Empty;

        foreach (var customer in Store.Customers)
        {
            if (customer.Status == CustomerStatus.Active)
            {
                activeCustomers++;
                activeCustomerValues += customer.DealValue;
            }
            else if (customer.Status == CustomerStatus.Lead)
            {
                leadCustomers++;
                leadCustomerValues += customer.DealValue;
            }
            else if (customer.Status == CustomerStatus.Lost)
            {
                lostCustomers++;
                lostCustomerValues += customer.DealValue;
            }
        }


        if (activeCustomers > 0)
        {
            var activeCustomersStat = $"Active: {activeCustomers} st, snitt {activeCustomerValues / activeCustomers}\n";
            stats = string.Concat(stats, activeCustomersStat);
        }
        if (leadCustomers > 0)
        {
            var leadCustomersStat = $"Active: {leadCustomers} st, snitt {leadCustomerValues / leadCustomers}\n";
            stats = string.Concat(stats, leadCustomersStat);
        }
        if (lostCustomers > 0)
        {
            var lostCustomersStat = $"Active: {lostCustomers} st, snitt {lostCustomerValues / lostCustomers}\n";
            stats = string.Concat(stats, lostCustomersStat);
        }

        Console.WriteLine(stats);
        return stats;
    }

    public string ExportCsv()
    {
        var result = "id;namn;epost\n";
        foreach (var customer in Store.Customers)
            result += $"{customer.Id};{customer.Name};{customer.Email}\n";

        return result;
    }
}
