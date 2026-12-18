using CrmApp.Data.Factory;
using CrmApp.Data.Interfaces;
using CrmApp.Data.Models.Customers;
using CrmApp.Utils;
using CrmApp.Core.Services;
using CrmApp.Core.Interfaces;
using CrmApp.Data.Storage;
using CrmApp.Data.Models;

namespace CrmApp.Tests;

public class PricingTests
{
    [Theory]
    [InlineData (CustomerType.Standard, 125)]
    [InlineData (CustomerType.Premium, 112.5)]
    [InlineData (CustomerType.Vip, 105)]
    [InlineData (CustomerType.Pro, 118.75)]
    public void Customers_Pay_Dif_For_100(CustomerType type, double expected)
    {
        ICustomer customer = CustomerFactory.Create(1, type, "Name", "Email", "Company", CustomerStatus.Lead, 123);

        var result = Pricing.Calc(customer.Type, 100);

        Assert.Equal (expected, result);
    }
}

public class HelpersTests
{
    [Theory]
    [InlineData ("@")]
    [InlineData ("anna@")]
    [InlineData ("anna@gmail")]
    [InlineData ("anna@gmail.")]
    public void EmailValidation_InvalidInputs_Returns_False(string email)
    {
        Assert.False(Helpers.IsValidEmail(email));
    }

    [Fact]
    public void Normal_email_is_valid()
    {
        Assert.True(Helpers.IsValidEmail("anna@example.test"));
    }
}

public class ServicesTests
{
    private readonly ICustomerService _customerService = new CustomerService();
    private readonly INoteService _noteService = new NoteService();
    private readonly ICrmService _crmService = new CrmService();

    public ServicesTests()
    {
        Store.Customers = new List<ICustomer>
        {
            new StandardCustomer (1) { Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", DealValue = 1250.10 },
            new PremiumCustomer (2) { Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget", DealValue = 980.20 }
        };
        Store.Notes = new List<Note>();
    }

    [Fact]
    public void Search_finds_customer_by_company()
    {
        var result = _customerService.Search("testbolaget");

        Assert.Single(result);
    }

    [Fact]
    public void Search_finds_customer_by_name_in_any_case()
    {
        var result = _customerService.Search("Anna");

        Assert.Single(result);
    }

    [Fact]
    public void Add_after_delete_gives_the_new_customer_id_4()
    {
        _customerService.Add("Cecilia", "cecilia@example.test");
        _customerService.Delete(2);
        _customerService.Add("David", "david@example.test");

        Assert.Equal(4, Store.Customers.LastOrDefault()?.Id);
    }

    [Fact]
    public void Total_value_is_the_sum_of_all_deals()
    {
        var total = _crmService.GetTotalValue();

        Assert.Equal(2230.3, total);
    }

    [Fact]
    public void Get_All_Customers_Returns_All()
    {
        var result = _customerService.GetAll();

        Assert.Equal(2, result.Count);

        _customerService.Add("NewCust", "NewComp");

        result = _customerService.GetAll();
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void Get_Customer_ById_Returns_Correct()
    {
        var result = _customerService.GetById(2);

        Assert.Equal("Bo Testsson", result?.Name);
    }

    /*[Fact]
    public void Update_Customer_ById_Updates_Expected_Customer()
    {
        var customer = _customerService.GetById(2);
        var newCustomer = new Customer()
        {
            Id = customer.Id,
            Name = "NewName",
            Company = customer.Company,
            Email = customer.Email,
        };

        _svc.Update(newCustomer);

        Assert.Equal("NewName", _svc.GetById(2).Name);
    }*/
}
