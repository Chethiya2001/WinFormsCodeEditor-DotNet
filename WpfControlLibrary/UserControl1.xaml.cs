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

namespace WpfControlLibrary
{
    /// <summary>
    /// Interaction logic for UserControl1.xaml
    /// </summary>
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }
        public string Text
        {
            get  => textEditor.Text;
            set => textEditor.Text = value; 
        }

        public static implicit operator UserControl1(System.Windows.Forms.UserControl v)
        {
            throw new NotImplementedException();
        }
    }

}
