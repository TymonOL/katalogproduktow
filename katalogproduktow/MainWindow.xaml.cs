using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.Eventing.Reader;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;


namespace katalogproduktow
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Produkt> Produkty { get; set; } = new ObservableCollection<Produkt>();
        private ICollectionView widok;
        public MainWindow()
        {
            InitializeComponent();
            KategorieComboBox.ItemsSource = new string[] { "Elektronika", "Odzież", "Książki", "Meble" };
            KategorieComboBox.SelectedIndex = 0;
            Produkty.Add(new Produkt { Nazwa = "Laptop", Cena = 2500, Ilosc = 5, Kategoria = "Elektronika" });
            Produkty.Add(new Produkt { Nazwa = "Koszula", Cena = 120, Ilosc = 10, Kategoria = "Odzież" });
            Produkty.Add(new Produkt { Nazwa = "Słuchawki", Cena = 2500, Ilosc = 5, Kategoria = "Elektronika" });
            Produkty.Add(new Produkt { Nazwa = "Monitor", Cena = 2500, Ilosc = 5, Kategoria = "Elektronika" });
            Produkty.Add(new Produkt { Nazwa = "Kurtka", Cena = 2500, Ilosc = 5, Kategoria = "Elektronika" });
            Produkty.Add(new Produkt { Nazwa = "Lalka (powieść)", Cena = 2500, Ilosc = 5, Kategoria = "Elektronika" });
            Produkty.Add(new Produkt { Nazwa = "Atlas świata", Cena = 2500, Ilosc = 5, Kategoria = "Elektronika" });
            Produkty.Add(new Produkt { Nazwa = "Krzesło biurowe", Cena = 2500, Ilosc = 5, Kategoria = "Elektronika" });
            //ListaProduktów.ItemsSource = produkty;


            List<Produkt> tanieProdukty = new List<Produkt>();
            foreach (var produkt in Produkty)
            {
                if (produkt.Cena < 100)
                {
                    tanieProdukty.Add(produkt);
                }
            }


            var tanieProduktyLinq = Produkty.Where(p => p.Cena < 100).ToList();

            var tanieProduktyLinqSorted = tanieProduktyLinq.OrderBy(p => p.Cena).ToList();

            var elektronikaProdukty = Produkty.Where(p => p.Kategoria == "Elektronika").ToList();

            var pierwszyProdukt = Produkty.FirstOrDefault(p => p.Kategoria == "Elektronika");

            DataContext = this;
            widok = CollectionViewSource.GetDefaultView(Produkty);
            widok.Filter = PasujeDoFiltra;
            FiltrKategoriiComboBox.ItemsSource = new string[] { "Wszystkie", "Elektronika", "Odzież", "Książki", "Meble" };
            FiltrKategoriiComboBox.SelectedIndex = 0;
            SortowanieComboBox.ItemsSource = new string[] { "Brak", "Nazwa rosnąco", "Nazwa malejąco", "Cena rosnąco", "Cena malejąco" };
            SortowanieComboBox.SelectedIndex = 0;
        }

        private bool PasujeDoFiltra(Object o)
        {
            if (o is not Produkt p) return false;
            string szukanaNazwa = SzukajTextBox.Text.Trim().ToLower();
            bool nazwaPasuje = string.IsNullOrEmpty(szukanaNazwa) || p.Nazwa.ToLower().Contains(szukanaNazwa);
            bool kategoriaPasuje = FiltrKategoriiComboBox.SelectedItem as string == "Wszystkie" ||
                                         p.Kategoria == FiltrKategoriiComboBox.SelectedItem as string;
            return nazwaPasuje && kategoriaPasuje;
        }

        private void SzukajTextBox_TextChanged(object sender, RoutedEventArgs e)
        {
            widok.Refresh();
        }
        private void Oblicz(object sender, RoutedEventArgs e)

        {
            // Pobranie danych z pól
            string nazwa = NazwaTextBox.Text;
            string kategoria = KategorieComboBox.Text;
            string cenaText = CenaTextBox.Text;
            string iloscText = IloscTextBox.Text;

            bool promocja = PromocjaCheckBox.IsChecked == true;

            // Sprawdzenie ceny
            if (!double.TryParse(cenaText, out double cena))
            {
                WynikTextBlock.Text = "Cena jest niepoprawna!";
                return;
            }

            // Sprawdzenie ilości
            if (!int.TryParse(iloscText, out int ilosc))
            {
                WynikTextBlock.Text = "Ilość jest niepoprawna!";
                return;
            }

            // Sprawdzenie wartości ujemnych
            if (cena < 0 || ilosc < 0)
            {
                WynikTextBlock.Text =
                    "Cena i ilość nie mogą być ujemne!";
                return;
            }

            // Obliczenie wartości zamówienia
            double wartoscZamowienia = cena * ilosc;

            // Naliczanie promocji 10%
            double rabat = 0;

            if (promocja)
            {
                rabat = wartoscZamowienia * 0.10;
                wartoscZamowienia -= rabat;
            }

            // Wyświetlenie wszystkich informacji
            WynikTextBlock.Text =
                $"Nazwa produktu: {nazwa}\n" +
                $"Kategoria: {kategoria}\n" +
                $"Cena: {cena:F2} zł\n" +
                $"Ilość: {ilosc}\n" +
                $"Promocja: {(promocja ? "Tak" : "Nie")}\n" +
                $"Rabat: {rabat:F2} zł\n" +
                $"Wartość zamówienia: {wartoscZamowienia:F2} zł";
        }

        private void DodajProdukt(object sender, RoutedEventArgs e)
        {
            string nazwa = NazwaTextBox.Text;
            double cena = double.Parse(CenaTextBox.Text);
            int ilosc = int.Parse(IloscTextBox.Text);
            string kategoria = KategorieComboBox.SelectedItem as string ?? "brak kategorii";

            Produkty.Add(new Produkt { Nazwa = nazwa, Cena = cena, Ilosc = ilosc, Kategoria = kategoria });
        }

        private void UsunProdukt(object sender, RoutedEventArgs e)
        {
            if (ListaProduktów.SelectedItem is Produkt wybranyProdukt)
            {
                MessageBoxResult wynik =
                    MessageBox.Show($"Czy na pewno chcesz usunąć produkt: {wybranyProdukt.Nazwa}?",
                    "Potwierdzenie", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (wynik == MessageBoxResult.Yes)
                {
                    Produkty.Remove(wybranyProdukt);
                }
                else
                {
                    MessageBox.Show("Nie wybrano produktu do usunięcia.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
        }

        private void PoleZaznaczone(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (ListaProduktów.SelectedItem is not Produkt p) return;
            // tego juz nie musimy sprawdzac bo w if sprawdzamy czy jest to Produkt 
            //Produkt p = ListaProduktów.SelectedItem as Produkt;
            NazwaTextBox.Text = p.Nazwa;
            CenaTextBox.Text = p.Cena.ToString("F2");
            IloscTextBox.Text = p.Ilosc.ToString();

        }

        private void Zapisz(object sender, RoutedEventArgs e)
        {
            if (ListaProduktów.SelectedItem is not Produkt p) return;
            if (!double.TryParse(CenaTextBox.Text, out double cena) || cena < 0) return;
            if (!int.TryParse(IloscTextBox.Text, out int ilosc) || ilosc < 0) return;
            string nazwa = NazwaTextBox.Text;
            p.Nazwa = nazwa;
            p.Cena = cena;
            p.Ilosc = ilosc;
            WynikTextBlock.Text = $"Zapisano zmiany dla produktu: {p.Nazwa}";
        }

        private void LinqTest(object sender, RoutedEventArgs e)
        {
            List<Produkt> braki = Produkty.Where(p => p.Ilosc == 0).ToList();
            List<string> brakNazwy = braki.Select(p => p.Nazwa).ToList();
            string brakNaStanie = string.Join(", ", brakNazwy);

            Produkt? zabawka = Produkty.FirstOrDefault(p => p.Kategoria == "Zabawki");

            string zabawkwaNazwa = zabawka == null ? "Brak" : zabawka.Nazwa;

            string finalnyTekst = String.Empty;
            finalnyTekst += "Brak na stanie:" + brakNaStanie + "\n";
            finalnyTekst += "Ilosc elektroniki:" + Produkty.Where(p => p.Kategoria == "Elektronika").Count() + "\n";
            finalnyTekst += "Droższe niż 5000 zł: " + Produkty.Any(p => p.Cena > 5000) + "\n";
            finalnyTekst += "Pierwsza zabawka: " + zabawkwaNazwa + "\n";

            MessageBox.Show(finalnyTekst, "Wyniki LINQ", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void SortowanieComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (widok == null) return;
            widok.SortDescriptions.Clear();
            switch (SortowanieComboBox.SelectedItem as string)
            {
                case "Alfabetycznie":
                    widok.SortDescriptions.Add(new SortDescription("Nazwa", ListSortDirection.Ascending));
                    break;
                case "Cena rosnąco":
                    widok.SortDescriptions.Add(new SortDescription("Cena", ListSortDirection.Ascending));
                    break;
                case "Cena malejąco":
                    widok.SortDescriptions.Add(new SortDescription("Cena", ListSortDirection.Descending));
                    break;
                default:
                    break;
            }
        }
    }
} 