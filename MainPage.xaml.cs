
namespace KosciMaui
{
    public partial class MainPage : ContentPage
    {
        private readonly Random random = new();

        public MainPage()
        {
            InitializeComponent();
        }

        private void Rzut(object? sender, EventArgs e)
        {
            var Kostki = new[] { Kostka1, Kostka2, Kostka3, Kostka4, Kostka5 };
            var sumaKropek = 0;

            foreach (var aktualnaKostka in Kostki)
            {
                var IloscKropek = random.Next(1, 7);
                aktualnaKostka.Source = $"kosc{IloscKropek}.png";
                sumaKropek += IloscKropek;
            }

            SumaKropekLabel.Text = $"Suma: {sumaKropek}";
//dodanieskryptu
        }
    }
}
