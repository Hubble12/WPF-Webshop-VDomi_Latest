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
using WPF_Webshop_VDomi.Model;

namespace WPF_Webshop_VDomi
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int idSzam = 0;
        int idSzam2 = 0;
        int idSzam3 = 0;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            
            lb1.Items.Remove(lb1.SelectedItem);

        }

        private void button2_Click(object sender, RoutedEventArgs e)
        {
            lb2.Items.Remove(lb2.SelectedItem);
        }

        private void button3_Click(object sender, RoutedEventArgs e)
        {
            lb3.Items.Remove(lb3.SelectedItem);
        }

        private void torol1_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void hozzaad_Click(object sender, RoutedEventArgs e)
        {
            Felhasznalo felhasznalo1 = new Felhasznalo(idSzam, textBox1.Text, textBox2.Text, textBox3.Text);
            lb1.Items.Add(felhasznalo1.ToString());
            idSzam++;
        }

        private void hozzaad2_Click(object sender, RoutedEventArgs e)
        {
            Ugyfel ugyfel1 = new Ugyfel(idSzam, textBox4.Text, textBox5.Text, textBox6.Text, textBox7.Text);
            lb2.Items.Add(ugyfel1.ToString());
            idSzam2++;
        }

        private void hozzaad3_Click(object sender, RoutedEventArgs e)
        {
            Termekek termek1 = new Termekek(idSzam3, textBox8.Text,Convert.ToInt32( textBox9.Text), Convert.ToInt32(textBox10.Text));
            lb3.Items.Add(termek1.ToString());
            idSzam3++;
        }
    }
}