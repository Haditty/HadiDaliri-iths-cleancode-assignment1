namespace CrmApp.Core.Interfaces
{
    public interface ICrmService
    {
        double GetTotalValue();
        void SendWelcomeMail(string email, string name);
        string Stats();
        string ExportCsv();
    }
}
