using CrmApp;
using CrmApp.Components.Pages;

namespace CrmApp.Tests;

    public class CharacterisationTest
{

    //[Fact]
    //public void CustomerId10_missing_while_navigating_to_next_page()
    //{
    //    var page = new Customer();
    //   customer = Enumerable.Range(1, 11).Select(id => new Customer { Id = id }).ToList();
    //}

    [Fact]
    public void DeletingCustomer_DoesNotDeleteItsNotes()
    {
        var service = new CrmService();
        Store.Customers = new List<Customer>
        {
            new Customer {Id = 1, Name="Nilan"},
            new Customer {Id = 2, Name="Seyon"}
        };

        Store.Notes = new List<Note>
        {
            new Note { Id =1,CustomerId=1, Text="Meeting"}
        };

        service.Delete(1);

        Assert.Null(service.GetById(1));
        Assert.Contains(service.GetNotes(), n => n.CustomerId == 1);
    }

    }

