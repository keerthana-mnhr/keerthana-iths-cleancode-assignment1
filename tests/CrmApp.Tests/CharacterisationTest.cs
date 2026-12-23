using CrmApp.Services;

namespace CrmApp.Tests;

[Collection("Store")]
    public class CharacterisationTest
{
    private readonly CrmService _service = new();
    private readonly NotesService _notesService = new();

    public CharacterisationTest()
    {
        Store.Customers = new List<Customer>
        {
            new Customer {Id = 1, Name="Nilan", Email="nilan@test.com"},
            new Customer {Id = 2, Name="Seyon", Email= "seyon@test.com"}
        };
        
    }



    //[Fact]
    //public void CustomerId10_missing_while_navigating_to_next_page()
    //{
    //    var page = new Customer();
    //   customer = Enumerable.Range(1, 11).Select(id => new Customer { Id = id }).ToList();
    //}

    [Fact]
    public void DeletingCustomer_DoesNotDeleteItsNotes()
    {
       
       
        Store.Notes = new List<Note>
        {
            new Note { Id =1,CustomerId=1, Text="Meeting"}
        };

        _service.Delete(1);

        Assert.Null(_service.GetById(1));
        Assert.Contains(_notesService.GetNotes(), n => n.CustomerId == 1);
    }

    [Fact]
    public void SavingDuplicateMailId_throwsException()
    {
        

        Assert.Throws<InvalidOperationException>(() => _service.Add(new Customer { Name = "Nyra", Email = "nilan@test.com" }));
    }
    }

