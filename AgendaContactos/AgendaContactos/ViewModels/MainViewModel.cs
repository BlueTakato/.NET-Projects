using AgendaContactos.Data;
using AgendaContactos.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;
using WPFApp.ViewModels;

namespace AgendaContactos.ViewModels
{
    internal class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        private DatabaseContext _db = new DatabaseContext();
        public ObservableCollection<Contacto> Contactos { get; set; } = new ObservableCollection<Contacto>();

        private string _newName;
        public string NewName { get => _newName; 
            set
            {
                _newName = value;
                OnPropertyChanged(nameof(NewName));
            }
        }

        private string _newEmail;
        public string NewEmail
        {
            get => _newEmail;
            set
            {
                _newEmail = value;
                OnPropertyChanged(nameof(NewEmail));
            }
        } 
        
        private string _newPhone;
        public string NewPhone { get => _newPhone; 
            set
            {
                _newPhone = value;
                OnPropertyChanged(nameof(NewPhone));
            }
        }

        public ICommand AddCommand { get; }

        public MainViewModel()
        {
            AddCommand = new RelayCommand(async (p) => await AddContact());
            LoadContacts();
        }

        private async void LoadContacts()
        {
            var contactos = await _db.GetContactos();
            Contactos.Clear();
            foreach (var contacto in contactos)
                Contactos.Add(contacto);
        }

        private async Task AddContact()
        {
            if (string.IsNullOrEmpty(_newName)) return;

            var newContact = new Contacto { Name = NewName, Phone = NewPhone, Email = NewEmail };
            await _db.Insert(newContact);
            Contactos.Add(newContact);
            NewName = string.Empty;
        }
    }
}
