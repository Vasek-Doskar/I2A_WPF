using System.Windows;

namespace I2A_WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 

    // CODE BEHIND 

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string hodnotaTextu = Vstup.Text;
            bool stav = int.TryParse(hodnotaTextu, out int cislo);
            if (stav)
            {
                MessageBox.Show($"Dvojnásobek {cislo} je {cislo * 2}");
            }
            else
            {
                MessageBox.Show("Vstupní hodnota není číslo","Chyba",MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}