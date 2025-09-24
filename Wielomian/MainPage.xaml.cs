using System;
namespace Wielomian
{
    class Wielomian
    {
        private double[] wspolczynniki;
        public Wielomian(double[] wsp)
        {
            // Robimy tablicę współczynników wielomianu o długości 16 (stopień < 16)
            wspolczynniki = new double[16];
            int len = Math.Min(wsp.Length, 16);
            for (int i = 0; i < len; i++)
            {
                wspolczynniki[i] = wsp[i];
            }
        }

        public double WartoscWielomianu(double x)
        {
            double wynik = 0;
            for (int i = 0; i < wspolczynniki.Length; i++)
            {
                wynik += wspolczynniki[i] * Math.Pow(x, i);
            }
            return wynik;
        }

        // Przeciążenie operatora +
        public static Wielomian operator +(Wielomian w1, Wielomian w2)
        {
            double[] suma = new double[16];
            for (int i = 0; i < 16; i++)
            {
                suma[i] = w1.wspolczynniki[i] + w2.wspolczynniki[i];
            }
            return new Wielomian(suma);
        }

        public override string ToString()
        {
            string wynik = "";
            for (int i = 0; i < wspolczynniki.Length; i++)
            {
                if (Math.Abs(wspolczynniki[i]) > 1e-12)
                {
                    wynik += $"{wspolczynniki[i]:F2}*x^{i} + ";
                }
            }
            if (wynik.Length > 3)
                wynik = wynik.Substring(0, wynik.Length - 3); // usuwamy ostatni " + "
            else
                wynik = "0";
            return wynik;
        }
    }
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();

            int n = 100;
            bool[] A = SitoEratostenesa(n);
            string wynik = "Liczby pierwsze w przedziale od 2 do 100: \n";

            for (int i = 2; i <= n; i++)
            {
                if (A[i])
                {
                    wynik += i + " ";
                }
            }
            wynikLabel.Text = wynik;
            // Przykład działania klasy Wielomian
            Wielomian p1 = new Wielomian(new double[] { 1, 2, 3 });
            Wielomian p2 = new Wielomian(new double[] { 0, 1, 4 });
            Wielomian suma = p1 + p2;

            wynikLabel.Text += "\n\nPrzykład działania klasy Wielomian:\n";
            wynikLabel.Text += "Wielomian p1: " + p1 + "\n";
            wynikLabel.Text += "Wielomian p2: " + p2 + "\n";
            wynikLabel.Text += "Suma p1 + p2: " + suma + "\n";
            wynikLabel.Text += "Wartość sumy dla x=2: " + suma.WartoscWielomianu(2);
        }
        bool[] SitoEratostenesa(int n)
        {
            bool[] A = new bool[n + 1];
            for (int i = 0; i <= n; i++)
                A[i] = true;

            A[0] = false;
            A[1] = false;

            int limit = (int)Math.Sqrt(n);

            for (int i = 2; i <= limit; i++)
            {
                if (A[i])
                {
                    for (int j = i * i; j <= n; j += i)
                    {
                        A[j] = false;
                    }
                }
            }

            return A;
        }
    }

}
