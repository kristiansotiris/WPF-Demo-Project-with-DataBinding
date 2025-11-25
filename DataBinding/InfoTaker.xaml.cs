using DataBinding.Data;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DataBinding
{
    /// <summary>
    /// Interaction logic for InfoTaker.xaml
    /// </summary>
    public partial class InfoTaker : UserControl
    {

        Person person = new()
        {
            Name = "Harry",
            Age = 30,
        };

        public InfoTaker()
        {
            InitializeComponent();
            this.DataContext = person;
        }

        private void Button_submit_infos(object sender, RoutedEventArgs e)
        {
            string personData = person.Name + " is " + person.Age + " years old ";
            MessageBox.Show(personData, "Info Service", MessageBoxButton.OK);
        }
    }
}
