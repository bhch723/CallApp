using CallApp.Models;

namespace CallApp.Services;

public interface IContactsService
{
    Task<ContactEntry?> PickContactAsync();
}
