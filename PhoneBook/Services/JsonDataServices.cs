using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using PhoneBook.Models;

namespace PhoneBook.Services
{
    public class JsonDataService : IDataService
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _options;

        public JsonDataService()
        {
            _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "contacts.json");
            _options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true
            };
        }

        public IEnumerable<Contact> LoadContacts()
        {
            if (!File.Exists(_filePath))
            {
                return new List<Contact>();
            }

            try
            {
                string json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<List<Contact>>(json, _options) ?? new List<Contact>();
            }
            catch (Exception)
            {
                return new List<Contact>();
            }
        }

        public void SaveContacts(IEnumerable<Contact> contacts)
        {
            string json = JsonSerializer.Serialize(contacts, _options);
            File.WriteAllText(_filePath, json);
        }
    }
}