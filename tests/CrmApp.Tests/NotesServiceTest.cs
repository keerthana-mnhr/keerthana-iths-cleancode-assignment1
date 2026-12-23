using CrmApp;

namespace CrmApp.Tests
{
    [Collection("Store")]
    public class NotesServiceTest
    {
        [Fact]
        public void AddNotes()
        {
          Store.Notes = new List<Note>();

            var service = new NotesServiceTest();
            var note = new Note
            {
                CustomerId = 1,
                Text= " Meeting"
            };

            service.AddNote(note);
            Assert.Single(service.GetNotes());

            Assert.Contains(service.GetNotes(), n => n.CustomerId == 1 && n.Text == " Meeting");
        }
    }
}
