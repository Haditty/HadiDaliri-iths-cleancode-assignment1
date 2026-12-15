using CrmApp.Components.Pages;
using CrmApp.Data.Models;
using CrmApp.Data.Models.Customers;
using System.Xml.Linq;

namespace CrmApp;

public interface ICrmService
{
    List<ICustomer> GetAll();
    ICustomer? GetById(int id);
    void AddCustomer(string name, string email, string company, CustomerType type, CustomerStatus status, double dealValue);
    void Update(ICustomer c);
    void Delete(int id);
    void Archive(int id);
    List<ICustomer> Search(string q);
    List<Note> GetNotes();
    void AddNote(int customerId, string text, DateTime due);
    void DeleteNote(int id);
    double GetTotalValue();
    void SendWelcomeMail(string email, string name);
    string Stats();
    string ExportCsv();
}

public class CrmService : ICrmService
{
    public List<ICustomer> GetAll() => Store.Customers;

    public ICustomer? GetById(int id) => Store.Customers.FirstOrDefault(c => c.Id == id);

    public void AddCustomer(string name, string email, string company, CustomerType type, CustomerStatus status, double dealValue)
    {
        if (Store.Customers.Any(x => x.Email == email))
            throw new InvalidOperationException("E-post finns redan");

        var id = Store.Customers.LastOrDefault()?.Id+1 ?? 1;
        ICustomer customer;

        if (type == CustomerType.Premium)
        {
            customer = new PremiumCustomer(id)
            {
                Name = name,
                Email = email,
                Company = company,
                Status = CustomerStatus.Lead,
                DealValue = dealValue
            };
        }
        else if (type == CustomerType.Vip)
        {
            customer = new VipCustomer(id)
            {
                Name = name,
                Email = email,
                Company = company,
                Status = CustomerStatus.Lead,
                DealValue = dealValue
            };
        }
        else
        {
            customer = new StandardCustomer(id)
            {
                Name = name,
                Email = email,
                Company = company,
                Status = CustomerStatus.Lead,
                DealValue = dealValue
            };
        }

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

    public List<ICustomer> Search(string q)
    {
        return Store.Customers
            .Where(c => c.Name.Contains(q) || c.Company.ToLower().Contains(q.ToLower()))
            .ToList();
    }

    public List<Note> GetNotes() => Store.Notes;

    public void AddNote(int customerId, string text, DateTime due)
    {
        var id = Store.Notes.LastOrDefault()?.Id+1 ?? 1;
        Store.Notes.Add( new Note (id, customerId)
        {
            Text = text,
            Due = due
        });
    }

    public void DeleteNote(int id)
    {
        Store.Notes.RemoveAll(n => n.Id == id);
    }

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
