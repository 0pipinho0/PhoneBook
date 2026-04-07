using System.Collections.ObjectModel;
using System.Linq;
using System.Text.RegularExpressions;
using PhoneBook.Models;

namespace PhoneBook.Helpers
{
    public static class ValidationHelper
    {
        public static bool ValidateContact(Contact contact, ObservableCollection<Contact> existingContacts, int excludeId = 0)
        {
            if (string.IsNullOrWhiteSpace(contact.FullName) || contact.FullName.Length < 2)
                return false;

            if (!ValidatePhoneNumber(contact.PhoneNumber))
                return false;

            if (!string.IsNullOrWhiteSpace(contact.Email) && !ValidateEmail(contact.Email))
                return false;

            // Проверка уникальности номера телефона
            if (existingContacts.Any(c => c.PhoneNumber == contact.PhoneNumber && c.Id != excludeId))
                return false;

            return true;
        }

        public static bool ValidatePhoneNumber(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;

            // Очистка от лишних символов
            string cleaned = Regex.Replace(phone, @"[^\d+]", "");

            // Проверка форматов: +7XXXXXXXXXX, 8XXXXXXXXXX, XXXXXXXXXX
            Regex regex = new Regex(@"^(\+7|8)?\d{10}$");
            return regex.IsMatch(cleaned);
        }

        public static bool ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return true;

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public static string FormatPhoneNumber(string phone)
        {
            string cleaned = Regex.Replace(phone, @"[^\d]", "");
            if (cleaned.Length == 11 && cleaned[0] == '7')
            {
                return $"+7 ({cleaned.Substring(1, 3)}) {cleaned.Substring(4, 3)}-{cleaned.Substring(7, 2)}-{cleaned.Substring(9, 2)}";
            }
            if (cleaned.Length == 11 && cleaned[0] == '8')
            {
                return $"+7 ({cleaned.Substring(1, 3)}) {cleaned.Substring(4, 3)}-{cleaned.Substring(7, 2)}-{cleaned.Substring(9, 2)}";
            }
            if (cleaned.Length == 10)
            {
                return $"+7 ({cleaned.Substring(0, 3)}) {cleaned.Substring(3, 3)}-{cleaned.Substring(6, 2)}-{cleaned.Substring(8, 2)}";
            }
            return phone;
        }
    }
}