using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using PhoneBook.Models;
using PhoneBook.Services;

namespace PhoneBook.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private readonly IDataService _dataService;
        private PhoneBookData _phoneBookData;
        private ICollectionView _filteredContacts;
        private Contact _selectedContact;
        private Contact _currentContact;
        private string _searchText = "";
        private string _selectedCategoryFilter = "Все";
        private string _statusMessage = "Готов к работе";
        private bool _isEditMode = false;

        public MainWindowViewModel()
        {
            _dataService = new JsonDataService();
            _phoneBookData = new PhoneBookData();

            Contacts = _phoneBookData.Contacts;

            // Инициализация команд
            AddCommand = new RelayCommand(obj => EnterAddMode());
            EditCommand = new RelayCommand(obj => EnterEditMode(), obj => SelectedContact != null);
            SaveCommand = new RelayCommand(obj => SaveContact(), obj => CanSaveContact());
            DeleteCommand = new RelayCommand(obj => DeleteContact(), obj => SelectedContact != null);
            CancelCommand = new RelayCommand(obj => CancelEditing());
            SearchCommand = new RelayCommand(obj => ApplyFilter());
            ExportCommand = new RelayCommand(obj => ExportToTxt());
            ExitCommand = new RelayCommand(obj => Application.Current.Shutdown());

            // Загрузка данных (синхронно)
            LoadContacts();
        }

        public ObservableCollection<Contact> Contacts { get; }

        public ICollectionView FilteredContacts
        {
            get { return _filteredContacts; }
            set { _filteredContacts = value; OnPropertyChanged(); }
        }

        public Contact SelectedContact
        {
            get { return _selectedContact; }
            set
            {
                _selectedContact = value;
                OnPropertyChanged();
                if (value != null && !IsEditMode)
                {
                    CurrentContact = (Contact)value.Clone();
                }
                (EditCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (DeleteCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public Contact CurrentContact
        {
            get { return _currentContact; }
            set { _currentContact = value; OnPropertyChanged(); (SaveCommand as RelayCommand)?.RaiseCanExecuteChanged(); }
        }

        public string SearchText
        {
            get { return _searchText; }
            set { _searchText = value; OnPropertyChanged(); ApplyFilter(); }
        }

        public string SelectedCategoryFilter
        {
            get { return _selectedCategoryFilter; }
            set { _selectedCategoryFilter = value; OnPropertyChanged(); ApplyFilter(); }
        }

        public string StatusMessage
        {
            get { return _statusMessage; }
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        public bool IsEditMode
        {
            get { return _isEditMode; }
            set { _isEditMode = value; OnPropertyChanged(); }
        }

        public RelayCommand AddCommand { get; private set; }
        public RelayCommand EditCommand { get; private set; }
        public RelayCommand SaveCommand { get; private set; }
        public RelayCommand DeleteCommand { get; private set; }
        public RelayCommand CancelCommand { get; private set; }
        public RelayCommand SearchCommand { get; private set; }
        public RelayCommand ExportCommand { get; private set; }
        public RelayCommand ExitCommand { get; private set; }

        public Array Categories => Enum.GetValues(typeof(ContactCategory));

        public string[] CategoryFilters => new[] { "Все", "Семья", "Работа", "Друзья", "Другое" };

        private void LoadContacts()
        {
            try
            {
                StatusMessage = "Загрузка контактов...";
                var contacts = _dataService.LoadContacts();

                foreach (var contact in contacts.OrderBy(c => c.FullName))
                {
                    _phoneBookData.Contacts.Add(contact);
                }

                FilteredContacts = CollectionViewSource.GetDefaultView(Contacts);
                FilteredContacts.Filter = FilterPredicate;
                UpdateStatusCount();
                StatusMessage = $"Загружено {Contacts.Count} контактов";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка загрузки: {ex.Message}";
            }
        }

        private bool FilterPredicate(object item)
        {
            Contact contact = item as Contact;
            if (contact == null) return false;

            bool matchesSearch = string.IsNullOrWhiteSpace(SearchText);

            if (!matchesSearch)
            {
                bool matchesName = contact.FullName.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0;
                bool matchesPhone = contact.PhoneNumber.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0;
                matchesSearch = matchesName || matchesPhone;
            }

            bool matchesCategory = SelectedCategoryFilter == "Все" ||
                string.Equals(contact.Category.ToString(), SelectedCategoryFilter, StringComparison.OrdinalIgnoreCase);

            return matchesSearch && matchesCategory;
        }

        private void ApplyFilter()
        {
            FilteredContacts?.Refresh();
            UpdateStatusCount();
        }

        private void UpdateStatusCount()
        {
            int count = FilteredContacts?.Cast<Contact>().Count() ?? 0;
            StatusMessage = $"Показано {count} из {Contacts.Count} контактов";
        }

        private void EnterAddMode()
        {
            IsEditMode = false;
            CurrentContact = new Contact { Category = ContactCategory.Другое };
        }

        private void EnterEditMode()
        {
            if (SelectedContact != null)
            {
                IsEditMode = true;
                CurrentContact = (Contact)SelectedContact.Clone();
            }
        }

        private bool CanSaveContact()
        {
            return CurrentContact != null &&
                   !string.IsNullOrWhiteSpace(CurrentContact.FullName) &&
                   !string.IsNullOrWhiteSpace(CurrentContact.PhoneNumber);
        }

        private void SaveContact()
        {
            if (CurrentContact == null || !CanSaveContact()) return;

            if (IsEditMode && SelectedContact != null)
            {
                _phoneBookData.Update(SelectedContact, CurrentContact);
                SelectedContact = CurrentContact;
                StatusMessage = "Контакт обновлён";
            }
            else
            {
                _phoneBookData.Add(CurrentContact);
                StatusMessage = "Контакт добавлен";
            }

            SaveContacts();
            CancelEditing();
            ApplyFilter();
        }

        private void DeleteContact()
        {
            if (SelectedContact == null) return;

            var result = MessageBox.Show($"Удалить контакт \"{SelectedContact.FullName}\"?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _phoneBookData.Delete(SelectedContact);
                SaveContacts();
                CancelEditing();
                ApplyFilter();
                StatusMessage = "Контакт удалён";
            }
        }

        private void CancelEditing()
        {
            IsEditMode = false;
            CurrentContact = null;

            if (SelectedContact != null)
            {
                CurrentContact = (Contact)SelectedContact.Clone();
            }
        }

        public void SaveContacts()
        {
            try
            {
                _dataService.SaveContacts(Contacts);
                StatusMessage = "Данные сохранены";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка сохранения: {ex.Message}";
            }
        }

        private void ExportToTxt()
        {
            
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}