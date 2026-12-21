using CrmApp.Data.Interfaces;
using CrmApp.Data.Models;
using CrmApp.Data.Models.Customers;

namespace CrmApp.Data.Storage;

public static class Store
{
    public static List<ICustomer> Customers = new()
    {
        new StandardCustomer (1)  { Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", Status = CustomerStatus.Active, DealValue = 1250.10 },
        new PremiumCustomer(2) { Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget", Status = CustomerStatus.Active, DealValue = 980.20 },
        new VipCustomer(3) { Name = "Cecilia Påhitt", Email = "cecilia@example.test", Company = "Påhitt & Co", Status = CustomerStatus.Lead, DealValue = 5000 },
        new StandardCustomer (4) { Name = "David Fiktiv", Email = "david@example.test", Company = "Fiktiv Data AB", Status = CustomerStatus.Lost, DealValue = 300.5 },
        new StandardCustomer (5) { Name = "Åsa Demo", Email = "asa@example.test", Company = "Demo Sverige", Status = CustomerStatus.Active, DealValue = 750 },
        new PremiumCustomer (6) { Name = "Erik Prov", Email = "erik@example.test", Company = "Provet AB", Status = CustomerStatus.Lead, DealValue = 2100.75 },
        new StandardCustomer (7) { Name = "Frida Mock", Email = "frida@example.test", Company = "Mockup Handel", Status = CustomerStatus.Active, DealValue = 410 },
        new VipCustomer (8) { Name = "Gustav Fake", Email = "gustav@example.test", Company = "Fake Fabriker", Status = CustomerStatus.Active, DealValue = 12000 },
        new StandardCustomer (9) { Name = "Hanna Syntet", Email = "hanna@example.test", Company = "Syntet Tjänster", Status = CustomerStatus.Lead, DealValue = 99.9 },
        new StandardCustomer (10) { Name = "Ivar Dummy", Email = "ivar@example.test", Company = "Dummy Design", Status = CustomerStatus.Active, DealValue = 640 },
        new PremiumCustomer (11) { Name = "Johanna Tänkt", Email = "johanna@example.test", Company = "Tänkt Konsult", Status = CustomerStatus.Lead, DealValue = 1800 },
    };

    public static List<Note> Notes = new()
    {
        new Note (1, 1) { Text = "Ring om offerten", Due = DateTime.Today.AddDays(-2) },
        new Note (2, 3) { Text = "Skicka avtal", Due = DateTime.Today },
        new Note (3, 8) { Text = "Boka möte", Due = DateTime.Today.AddDays(3)},
        new Note (4, 2) { Text = "Följ upp faktura", Due = DateTime.Today.AddDays(1)},
    };
}
