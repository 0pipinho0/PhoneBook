using System.Collections.Generic;
using PhoneBook.Models;

namespace PhoneBook.Services
{
    public interface IDataService
    {
        IEnumerable<Contact> LoadContacts();      
        void SaveContacts(IEnumerable<Contact> contacts);  
    }
}