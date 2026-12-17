using CrmApp.Core.Interfaces;
using CrmApp.Data.Models;
using CrmApp.Data.Storage;

namespace CrmApp.Core.Services
{
    public class NoteService : INoteService
    {
        public List<Note> GetAll() => Store.Notes;

        public void Add(int customerId, DateTime due, string text = "")
        {
            var id = Store.Notes.LastOrDefault()?.Id + 1 ?? 1;
            Store.Notes.Add(new Note(id, customerId)
            {
                Text = text,
                Due = due
            });
        }

        public void Delete(int id)
        {
            Store.Notes.RemoveAll(n => n.Id == id);
        }
    }
}
