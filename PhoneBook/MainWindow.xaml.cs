using System.Windows;
using PhoneBook.ViewModels;

namespace PhoneBook
{
    public partial class MainWindow : Window
    {
        private MainWindowViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = (MainWindowViewModel)DataContext;
            this.Closing += (s, e) => _viewModel.SaveContacts();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Телефонная книга v1.0\n\nРазработано с использованием WPF и MVVM",
                "О программе",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}