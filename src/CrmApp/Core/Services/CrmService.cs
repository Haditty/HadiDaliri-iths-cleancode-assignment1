using CrmApp.Core.Interfaces;
using CrmApp.Data.Models.Customers;
using CrmApp.Data.Storage;

namespace CrmApp.Core.Services;

public class CrmService : ICrmService
{
    public double GetTotalValue() => Store.Customers.Sum(c => c.DealValue);

    public void SendWelcomeMail(string email, string name)
    {
        Console.WriteLine("Skickar mejl till " + email + ": Välkommen " + name);
    }

    public string Stats()
    {
        int a = 0, b = 0, d = 0;
        double sa = 0, sb = 0, sd = 0;
        foreach (var x in Store.Customers)
        {
            if (x.Status == CustomerStatus.Active) { a++; sa += x.DealValue; }
            else if (x.Status == CustomerStatus.Lead) { b++; sb += x.DealValue; }
            else if (x.Status == CustomerStatus.Lost) { d++; sd += x.DealValue; }
        }
        string r = "";
        if (a > 0) r += "Active: " + a + " st, snitt " + sa / a + "\n";
        if (b > 0) r += "Lead: " + b + " st, snitt " + sb / b + "\n";
        if (d > 0) r += "Lost: " + d + " st, snitt " + sd / d + "\n";
        Console.WriteLine(r);
        return r;
    }

    public string ExportCsv()
    {
        var s = "id;namn;epost\n";
        foreach (var c in Store.Customers)
            s += c.Id + ";" + c.Name + ";" + c.Email + "\n";
        return s;
    }
}
