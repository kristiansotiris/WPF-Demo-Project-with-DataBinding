using DataBinding.Data;
using System.Collections.ObjectModel;
using System.Windows;

namespace DataBinding
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<Person> people = new()
        {
            new Person()
            {
                Age = 30, Name = "Jefry"
            },
            new Person()
            {
                Age = 30, Name = "Chris"
            },
            new Person()
            {
                Age = 30, Name = "Maria"
            },
            new Person()
            {
                Age = 30, Name = "Dina"
            },
            new Person()
            {
                Age = 30, Name = "Mike"
            }
        };
        public MainWindow()
        {
            InitializeComponent();
            ListBoxPeople.ItemsSource = people;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var selectedItems = ListBoxPeople.SelectedItems.Cast<Person>().ToList();

            foreach(var item in selectedItems)
            {
                people.Remove(item);
                var messageData = item.Name + " has been deleted" + " ! ";
                MessageBox.Show(messageData, "Deleting Data", MessageBoxButton.OK);
            }
        }
    }
}