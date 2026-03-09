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

namespace WpfAppDinRacs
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

        private void sliOszlop_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!(sender is Slider) || sliOszlop == null || sliSor == null || racs == null)
            {
                return;
            }


            // A rács újragenerálása a csúszka értékének változásakor
            racs.ColumnDefinitions.Clear();  // Először töröljük a meglévő oszlopokat és sorokat
            racs.RowDefinitions.Clear();
            racs.Children.Clear(); // Töröljük a gyerek elemeket is, hogy újra hozzáadhassuk őket

            int oszlopSzam = (int)sliOszlop.Value;
            int sorSzam = (int)sliSor.Value;

            // Oszlopok és sorok hozzáadása a rácshoz
            for (int oszlopIndex = 0; oszlopIndex < oszlopSzam; oszlopIndex++)
            {
                racs.ColumnDefinitions.Add(new ColumnDefinition());
            }
            for (int sorIndex = 0; sorIndex < sorSzam; sorIndex++)
            {
                racs.RowDefinitions.Add(new RowDefinition());
            }

            // Ellipse elemek hozzáadása a rácshoz
            for (int oszlopIndex = 0; oszlopIndex < oszlopSzam; oszlopIndex++)
            {
                for (int sorIndex = 0; sorIndex < sorSzam; sorIndex++)
                {
                    Ellipse ellipse = new Ellipse();
                    ellipse.Fill = new SolidColorBrush(Colors.Blue);
                    // Az egér belépésekor a szín megváltozik
                    // A += operátor használata azt jelenti, hogy hozzáadunk egy eseménykezelőt az eseményhez. Ez lehetővé teszi, hogy több eseménykezelőt is hozzárendeljünk ugyanahhoz az eseményhez, és mindegyikük végrehajtódjon, amikor az esemény bekövetkezik. Ha csak egyetlen eseménykezelőt szeretnénk hozzárendelni, akkor használhatnánk a = operátort, de a += használata általában ajánlott, mert lehetővé teszi a rugalmasságot és a bővíthetőséget.
                    ellipse.MouseEnter += Ellipse_MouseEnter;

                    // Az oszlopIndex és sorIndex értékek alapján helyezzük el az Ellipse elemeket a rácsban
                    Grid.SetColumn(ellipse, oszlopIndex);
                    Grid.SetRow(ellipse, sorIndex);

                    // Az Ellipse elemet hozzáadjuk a rácshoz
                    racs.Children.Add(ellipse);
                }
            }
        }

        private void Ellipse_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Ellipse)
            {
                (sender as Ellipse).Fill = new SolidColorBrush(Colors.Red);
            }
        }
    }
}