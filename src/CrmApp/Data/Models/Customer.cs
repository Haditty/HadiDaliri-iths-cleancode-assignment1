namespace CrmApp.Data.Models;

public enum CustomerType
{
    Standard,
    Premium,
    Vip
}

public enum CustomerStatus
{
    Lead,
    Archived,
    Active,
    Lost
}

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public CustomerType Type { get; set; } = CustomerType.Standard;
    public CustomerStatus Status { get; set; } = CustomerStatus.Lead;
    public double DealValue { get; set; }

    public virtual void Archive()
    {
        Status = CustomerStatus.Archived;
    }
}
