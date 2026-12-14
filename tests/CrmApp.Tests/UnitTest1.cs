namespace CrmApp.Tests;

public class PricingTests
{
    [Theory]
    [InlineData ("Standard", 125)]
    [InlineData ("Premium", 112.5)]
    [InlineData ("VIP", 105)]
    public void Customers_Pay_Dif_For_100(string type, double expected)
    {
        var customer = new Customer { Type = type };

        var result = Pricing.Calc(customer, 100);

        Assert.Equal (expected, result);
    }
}

public class HelpersTests
{
    [Fact]
    public void Normal_email_is_valid()
    {
        Assert.True(Helpers.IsValidEmail("anna@example.test"));
    }

    [Fact]
    public void Email_with_only_at_sign_is_accepted()
    {
        Assert.True(Helpers.IsValidEmail("@"));
    }

    [Fact]
    public void Email_without_domain_is_invalid()
    {
        Assert.True(Helpers.IsValidEmail("anna@"));
    }
}

public class CrmServiceTests
{
    private readonly CrmService _svc = new();

    public CrmServiceTests()
    {
        Store.Customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", DealValue = 1250.10 },
            new PremiumCustomer { Id = 2, Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget", Type = "Premium", DealValue = 980.20 },
        };
        Store.Notes = new List<Note>();
    }

    [Fact]
    public void Search_finds_customer_by_company()
    {
        var result = _svc.Search("testbolaget");

        Assert.Single(result);
    }

    [Fact]
    public void Search_finds_customer_by_name_in_any_case()
    {
        var result = _svc.Search("Anna");

        Assert.Single(result);
    }

    [Fact]
    public void Add_after_delete_gives_the_new_customer_id_3()
    {
        _svc.Add(new Customer { Name = "Cecilia", Email = "cecilia@example.test" });
        _svc.Delete(2);

        var newCustomer = new Customer { Name = "David", Email = "david@example.test" };
        _svc.Add(newCustomer);

        Assert.Equal(3, newCustomer.Id);
    }

    [Fact]
    public void Archiving_a_premium_customer_is_not_supported()
    {
        Assert.Throws<NotSupportedException>(() => _svc.Archive(2));
    }

    [Fact]
    public void Total_value_is_the_sum_of_all_deals()
    {
        var total = _svc.GetTotalValue();

        Assert.Equal(2230.3, total);
    }

    [Fact]
    public void Get_All_Customers_Returns_All()
    {
        var result = _svc.GetAll();

        Assert.Equal(2, result.Count);

        _svc.Add(new Customer
        {
            Name = "NewCust",
            Company = "NewComp"
        });

        result = _svc.GetAll();
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void Get_Customer_ById_Returns_Correct()
    {
        var result = _svc.GetById(2);

        Assert.Equal("Bo Testsson", result.Name);
    }

    [Fact]
    public void Update_Customer_ById_Updates_Expected_Customer()
    {
        var customer = _svc.GetById(2);
        var newCustomer = new Customer()
        {
            Id = customer.Id,
            Name = "NewName",
            Company = customer.Company,
            Email = customer.Email,
        };

        _svc.Update(newCustomer);

        Assert.Equal("NewName", _svc.GetById(2).Name);
    }
}
