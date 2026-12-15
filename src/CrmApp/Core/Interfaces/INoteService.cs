using CrmApp.Data.Models;

namespace CrmApp.Core.Interfaces
{
    public interface INoteService
    {
        List<Note> GetAll();
        void Add(int customerId, string text, DateTime due);
        void Delete(int id);
    }
}
