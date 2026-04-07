using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PhoneBook.Models
{
    public enum ContactCategory
    {
        Семья,
        Работа,
        Друзья,
        Другое
    }

    public class Contact : INotifyPropertyChanged, ICloneable
    {
        private int _id;
        private string _fullName = string.Empty;
        private string _phoneNumber = string.Empty;
        private string _email = string.Empty;
        private ContactCategory _category = ContactCategory.Другое;
        private DateTime _createdAt;

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        public string FullName
        {
            get => _fullName;
            set { _fullName = value; OnPropertyChanged(); }
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set { _phoneNumber = value; OnPropertyChanged(); }
        }

        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        public ContactCategory Category
        {
            get => _category;
            set { _category = value; OnPropertyChanged(); }
        }

        public DateTime CreatedAt
        {
            get => _createdAt;
            set { _createdAt = value; OnPropertyChanged(); }
        }

        public Contact()
        {
            CreatedAt = DateTime.Now;
        }

        public object Clone()
        {
            return new Contact
            {
                Id = this.Id,
                FullName = this.FullName,
                PhoneNumber = this.PhoneNumber,
                Email = this.Email,
                Category = this.Category,
                CreatedAt = this.CreatedAt
            };
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}