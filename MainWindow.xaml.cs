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

namespace generatorHasla
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click_Generuj(object sender, RoutedEventArgs e)
        {
            string alfabet = "qwertyuiopasdfghjklzxcvbnm";
            string alfabetDuzy = "QWERTYUIOPASDFGHJKLZXCVBNM";
            string cyfry = "1234567890";
            string znaki = "!@#$%^&*()";
            string haslo = "";
            string pulaZnakow = "";


            if (checkboxMalelitery.IsChecked == true)
            {
                pulaZnakow += alfabet;
            }
               
            if (checkboxDuzelitery.IsChecked == true)
            {
                pulaZnakow += alfabetDuzy;
            }
              
            if (checkboxCyfry.IsChecked == true)
            {
                pulaZnakow += cyfry;
            }
                
            if (checkboxZnaki.IsChecked == true)
            {
                pulaZnakow += znaki;
            }
              



            int iloscZnakow = int.Parse(liczbaZnakowTextBox.Text);
            Random random = new Random();

            for (int i = 0; i < iloscZnakow; i++)
            {
                int indeks = random.Next(pulaZnakow.Length);
                haslo += pulaZnakow[indeks];
            }

            MessageBox.Show(haslo);
        }
    }
}