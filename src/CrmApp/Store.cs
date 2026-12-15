using CrmApp.Data.Models;

namespace CrmApp;

public static class Store
{
    public static List<Customer> Customers = new()
    {
        new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", Type = CustomerType.Standard, Status = CustomerStatus.Active, DealValue = 1250.10 },
        new PremiumCustomer { Id = 2, Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget", Type = CustomerType.Premium, Status = CustomerStatus.Active, DealValue = 980.20 },
        new Customer { Id = 3, Name = "Cecilia Påhitt", Email = "cecilia@example.test", Company = "Påhitt & Co", Type = CustomerType.Vip, Status = CustomerStatus.Lead, DealValue = 5000 },
        new Customer { Id = 4, Name = "David Fiktiv", Email = "david@example.test", Company = "Fiktiv Data AB", Type = CustomerType.Standard, Status = CustomerStatus.Lost, DealValue = 300.5 },
        new Customer { Id = 5, Name = "Åsa Demo", Email = "asa@example.test", Company = "Demo Sverige", Type = CustomerType.Standard, Status = CustomerStatus.Active, DealValue = 750 },
        new PremiumCustomer { Id = 6, Name = "Erik Prov", Email = "erik@example.test", Company = "Provet AB", Type = CustomerType.Premium, Status = CustomerStatus.Lead, DealValue = 2100.75 },
        new Customer { Id = 7, Name = "Frida Mock", Email = "frida@example.test", Company = "Mockup Handel", Type = CustomerType.Standard, Status = CustomerStatus.Active, DealValue = 410 },
        new Customer { Id = 8, Name = "Gustav Fake", Email = "gustav@example.test", Company = "Fake Fabriker", Type = CustomerType.Vip, Status = CustomerStatus.Active, DealValue = 12000 },
        new Customer { Id = 9, Name = "Hanna Syntet", Email = "hanna@example.test", Company = "Syntet Tjänster", Type = CustomerType.Standard, Status = CustomerStatus.Lead, DealValue = 99.9 },
        new Customer { Id = 10, Name = "Ivar Dummy", Email = "ivar@example.test", Company = "Dummy Design", Type = CustomerType.Standard, Status = CustomerStatus.Active, DealValue = 640 },
        new Customer { Id = 11, Name = "Johanna Tänkt", Email = "johanna@example.test", Company = "Tänkt Konsult", Type = CustomerType.Premium, Status = CustomerStatus.Lead, DealValue = 1800 },
    };

    public static List<Note> Notes = new()
    {
        new Note { Id = 1, CustomerId = 1, Text = "Ring om offerten", Due = DateTime.Today.AddDays(-2) },
        new Note { Id = 2, CustomerId = 3, Text = "Skicka avtal", Due = DateTime.Today },
        new Note { Id = 3, CustomerId = 8, Text = "Boka möte", Due = DateTime.Today.AddDays(3) },
        new Note { Id = 4, CustomerId = 2, Text = "Följ upp faktura", Due = DateTime.Today.AddDays(1) },
    };
}
