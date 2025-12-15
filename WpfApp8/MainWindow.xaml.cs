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

namespace WpfApp8
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            List<Person> list = CreatePeople();

            foreach (Person p in list)
            {
                Contacts.Children.Add(new PersonControl(p));
            }
        }

        private List<Person> CreatePeople()
        {
            return new List<Person>()
            {
                new Person(){ FirstName="Noam", LastName="Cohen", Phone="0525555555", ImageName="C:\\Users\\User\\source\\repos\\WpfApp8\\WpfApp8\\photos\\images.jpg"},
                new Person(){ FirstName="Dan", LastName="Cohen", Phone="05083674863", ImageName="C:\\Users\\User\\source\\repos\\WpfApp8\\WpfApp8\\photos\\הורדה (1).jpg"},
                new Person(){ FirstName="Omer", LastName="Cohen", Phone="05085488488", ImageName="C:\\Users\\User\\source\\repos\\WpfApp8\\WpfApp8\\photos\\הורדה (2).jpg"},
                new Person(){ FirstName="Ron", LastName="Cohen", Phone="05086463488", ImageName="C:\\Users\\User\\source\\repos\\WpfApp8\\WpfApp8\\photos\\הורדה (3).jpg"},
                new Person(){ FirstName="Paz", LastName="Cohen", Phone="05043584348", ImageName="C:\\Users\\User\\source\\repos\\WpfApp8\\WpfApp8\\photos\\הורדה (4).jpg"},
                new Person(){ FirstName="Adi", LastName="Cohen", Phone="05034538435", ImageName="C:\\Users\\User\\source\\repos\\WpfApp8\\WpfApp8\\photos\\הורדה (5).jpg"},
                new Person(){ FirstName="Liam", LastName="Cohen", Phone="0508432384", ImageName="C:\\Users\\User\\source\\repos\\WpfApp8\\WpfApp8\\photos\\הורדה (6).jpg"},
                new Person(){ FirstName="Ravid", LastName="Cohen", Phone="0508345388", ImageName="C:\\Users\\User\\source\\repos\\WpfApp8\\WpfApp8\\photos\\הורדה (7).jpg"},
                new Person(){ FirstName="Yanai", LastName="Cohen", Phone="0508234384", ImageName="C:\\Users\\User\\source\\repos\\WpfApp8\\WpfApp8\\photos\\הורדה (8).jpg"},
                new Person(){ FirstName="Eitan", LastName="Cohen", Phone="0505438438", ImageName="C:\\Users\\User\\source\\repos\\WpfApp8\\WpfApp8\\photos\\הורדה (9).jpg"},
            };

        }
    }
}