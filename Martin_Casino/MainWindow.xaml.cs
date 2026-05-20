using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace PremiumCasino
{
    public partial class MainWindow : Window
    {
        private Random rng = new Random();

        // állítható szimbólumszám bevezetése
   
        private const int SYMBOL_COUNT = 4;

        //  képek helyett emoji szimbólumok használata
        private string[] allSymbols = { "🍒", "🍋", "🍇", "🍉", "🍎", "🥝", "🍓", "🍍" };
        private string[] activeSymbols;

        //  egyenleg és pörgetési költség kezelése
        private int balance = 100;
        private int spinCost = 10;

        private int final1;
        private int final2;
        private int final3;


        private int tickCount = 0;
        private int maxTicks = 20;

        private DispatcherTimer timer = new DispatcherTimer();

        public MainWindow()
        {
            InitializeComponent();

            activeSymbols = new string[SYMBOL_COUNT];
            Array.Copy(allSymbols, activeSymbols, SYMBOL_COUNT);

            timer.Interval = TimeSpan.FromMilliseconds(90);
            timer.Tick += SpinAnimation;

            ShowStartState();
            UpdateBalance();
        }

        private void ShowStartState()
        {
            SetReel(Reel1Top, Reel1Middle, Reel1Bottom, rng.Next(activeSymbols.Length));
            SetReel(Reel2Top, Reel2Middle, Reel2Bottom, rng.Next(activeSymbols.Length));
            SetReel(Reel3Top, Reel3Middle, Reel3Bottom, rng.Next(activeSymbols.Length));
        }

        private void SetReel(TextBlock top, TextBlock middle, TextBlock bottom, int centerIndex)
        {
            int topIndex = (centerIndex - 1 + activeSymbols.Length) % activeSymbols.Length;
            int bottomIndex = (centerIndex + 1) % activeSymbols.Length;

            top.Text = activeSymbols[topIndex];
            middle.Text = activeSymbols[centerIndex];
            bottom.Text = activeSymbols[bottomIndex];
        }

        private void Spin_Click(object sender, RoutedEventArgs e)
        {
            if (timer.IsEnabled)
                return;

            if (balance < spinCost)
            {
                ResultText.Text = "Nincs elég kredited!";
                return;
            }

            balance -= spinCost;
            UpdateBalance();

            ResultText.Text = "Pörgetés folyamatban...";
            SpinButton.IsEnabled = false;

            final1 = rng.Next(activeSymbols.Length);
            final2 = rng.Next(activeSymbols.Length);
            final3 = rng.Next(activeSymbols.Length);

            tickCount = 0;
            timer.Start();
        }

        private void SpinAnimation(object sender, EventArgs e)
        {
            tickCount++;

            SetReel(Reel1Top, Reel1Middle, Reel1Bottom, rng.Next(activeSymbols.Length));
            SetReel(Reel2Top, Reel2Middle, Reel2Bottom, rng.Next(activeSymbols.Length));
            SetReel(Reel3Top, Reel3Middle, Reel3Bottom, rng.Next(activeSymbols.Length));

            if (tickCount >= maxTicks)
            {
                timer.Stop();

                SetReel(Reel1Top, Reel1Middle, Reel1Bottom, final1);
                SetReel(Reel2Top, Reel2Middle, Reel2Bottom, final2);
                SetReel(Reel3Top, Reel3Middle, Reel3Bottom, final3);

                SpinButton.IsEnabled = true;
                CheckWin();
            }
        }

        // nyerés és vesztés ellenőrzésének hozzáadása
        private void CheckWin()
        {
            if (final1 == final2 && final2 == final3)
            {
                balance += 50;
                ResultText.Text = "Nyertél! 3 egyforma: +50 kredit";
            }
            else if (final1 == final2 || final2 == final3 || final1 == final3)
            {
                balance += 20;
                ResultText.Text = "Nyertél! 2 egyforma: +20 kredit";
            }
            else
            {
                ResultText.Text = "Most nem nyertél.";
            }

            UpdateBalance();
        }

        private void UpdateBalance()
        {
            BalanceText.Text = "Egyenleg: " + balance + " kredit";
        }
    }
}