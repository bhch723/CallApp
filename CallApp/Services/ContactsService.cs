using CallApp.Models;

namespace CallApp.Services;

public class ContactsService : IContactsService
{
    public Task<ContactEntry?> PickContactAsync()
    {
        var contact = new ContactEntry("Taylor Jordan", "+1 555 0134");
        return Task.FromResult<ContactEntry?>(contact);
    }
}
