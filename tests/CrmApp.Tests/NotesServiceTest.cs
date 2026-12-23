using CrmApp;
using CrmApp.Services;

namespace CrmApp.Tests
{
    [Collection("Store")]
    public class NotesServiceTest
    {
        private readonly NotesService _service = new NotesService();
        public NotesServiceTest()
        {
            Store.Notes = new List<Note>();
        }
        [Fact]
        public void AddNotes()
        {
                      
            var note = new Note
            {
                CustomerId = 1,
                Text= " Meeting"
            };

            _service.AddNote(note);
            Assert.Single(_service.GetNotes());

            Assert.Contains(_service.GetNotes(), n => n.CustomerId == 1 && n.Text == " Meeting");
        }

        [Fact]
        public void DeleteNotes_DeletesTheSelectedNote()
        {
            
            _service.AddNote(new Note
            {
                CustomerId= 1,
                Text="Message"
            });

            _service.AddNote(new Note
            {
                CustomerId = 2,
                Text = "call"
            });

            _service.DeleteNote(1);
            Assert.Single(_service.GetNotes());
            Assert.Contains(_service.GetNotes(), n => n.CustomerId == 2);

        }
    }
}
