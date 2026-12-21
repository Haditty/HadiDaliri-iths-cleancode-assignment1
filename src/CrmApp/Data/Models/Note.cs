namespace CrmApp.Data.Models;

public class Note
{
    public int Id { get; }
    public int CustomerId { get; }
    public string Text { get; set; } = string.Empty;
    public DateTime Due { get; set; }
    public bool Done { get; set; }

    public Note (int id, int customerId)
    {
        Id = id;
        CustomerId = customerId;
    }
}
