using System.Collections.ObjectModel;
using System.Linq;
using System.Collections.Generic;
using System;

namespace PhoneBook.Models
{
    public class PhoneBookData
    {
        public ObservableCollection<Contact> Contacts { get; set; }

        public PhoneBookData()
        {
            Contacts = new ObservableCollection<Contact>();
        }

        public PhoneBookData(IEnumerable<Contact> contacts)
        {
            Contacts = new ObservableCollection<Contact>(contacts);
        }

        public void Add(Contact contact)
        {
            int maxId = Contacts.Count > 0 ? Contacts.Max(c => c.Id) : 0;
            contact.Id = maxId + 1;
            contact.CreatedAt = DateTime.Now;
            Contacts.Add(contact);
        }

        public void Update(Contact oldContact, Contact newContact)
        {
            var index = Contacts.IndexOf(oldContact);
            if (index != -1)
            {
                newContact.Id = oldContact.Id;
                newContact.CreatedAt = oldContact.CreatedAt;
                Contacts[index] = newContact;
            }
        }

        public void Delete(Contact contact)
        {
            Contacts.Remove(contact);
        }

        public IEnumerable<Contact> Find(string searchText)
        {
            return Contacts.Where(c =>
                c.FullName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                c.PhoneNumber.Contains(searchText));
        }
    }
}