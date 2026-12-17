using CrmApp.Data.Models;

namespace CrmApp.Core.Interfaces
{
    public interface INoteService
    {
        List<Note> GetAll();
        void Add(int customerId, DateTime due, string text = "");
        void Delete(int id);
    }
}
