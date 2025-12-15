using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
    /// Interaction logic for PersonControl.xaml
    /// </summary>
    public partial class PersonControl : UserControl
    {
        public PersonControl(Person p)
        {
            InitializeComponent();
            this.textName.Text = p.FirstName+ " " + p.LastName;
            this.textPhone.Text =  p.Phone;

            this.image.Source = new BitmapImage(
                new Uri($"photos/{p.ImageName}", UriKind.Relative));
        }
    }
}
