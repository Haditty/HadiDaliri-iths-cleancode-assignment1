using CrmApp.Data.Interfaces;

namespace CrmApp.Data.Models.Customers;

public enum CustomerType
{
    Standard,
    Premium,
    Vip,
    Pro
}

public enum CustomerStatus
{
    Lead,
    Archived,
    Active,
    Lost
}

public abstract class CustomerBase : ICustomer
{
    public int Id { get; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public CustomerType Type { get; }
    public CustomerStatus Status { get; set; } = CustomerStatus.Lead;
    public double DealValue { get; set; }

    public CustomerBase (int id, CustomerType type)
    {
        Id = id;
        Type = type;
    }

    public virtual void Archive()
    {
        Status = CustomerStatus.Archived;
    }
}
