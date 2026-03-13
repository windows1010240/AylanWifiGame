using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;
using Windows.Storage;
using Windows.Media.Playback;
using Windows.Media.Core;

// The Blank Page item template is documented at http://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace AylanWifiGame
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        Random rand = new Random();

        int score = 0;
        int timeLeft = 30;
        int highScore = 0;

        DispatcherTimer gameTimer = new DispatcherTimer();


        public MainPage()
        {
            this.InitializeComponent();

            LoadHighScore();

            MoveWifi();

            gameTimer.Interval = TimeSpan.FromMilliseconds(700);
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();

            // Event pour suivre la souris
            this.PointerMoved += MainPage_PointerMoved;
        }

        // Wi-Fi qui fuit la souris
        private void MainPage_PointerMoved(object sender, PointerRoutedEventArgs e)
        {
            if (!WifiButton.IsEnabled) return;

            var point = e.GetCurrentPoint(this);
            double mouseX = point.Position.X;
            double mouseY = point.Position.Y;

            double wifiX = Canvas.GetLeft(WifiButton) + WifiButton.Width / 2;
            double wifiY = Canvas.GetTop(WifiButton) + WifiButton.Height / 2;

            double distance = Math.Sqrt(Math.Pow(mouseX - wifiX, 2) + Math.Pow(mouseY - wifiY, 2));

            if (distance < 120) // si la souris est proche
            {
                MoveWifi(); // le bouton s’échappe
            }
        }

        void MoveWifi()
        {
            double x = rand.Next(0, 700);
            double y = rand.Next(0, 400);

            Canvas.SetLeft(WifiButton, x);
            Canvas.SetTop(WifiButton, y);

            // Wi-Fi doré aléatoire
            int chance = rand.Next(0, 10);
            if (chance == 1)
            {
                double bx = rand.Next(0, 700);
                double by = rand.Next(0, 400);

                Canvas.SetLeft(GoldenWifi, bx);
                Canvas.SetTop(GoldenWifi, by);

                GoldenWifi.Visibility = Visibility.Visible;
            }
        }

        private void WifiButton_Click(object sender, RoutedEventArgs e)
        {
            score++;
            ScoreText.Text = "Score : " + score;

            PlayWifiSound();

            if (AylanMode.IsOn)
            {
                WifiButton.Width = 200;
                WifiButton.Height = 200;
                WifiButton.FontSize = 100;
            }

            MoveWifi();
        }

        private void GoldenWifi_Click(object sender, RoutedEventArgs e)
        {
            score += 10;
            ScoreText.Text = "Score : " + score;

            GoldenWifi.Visibility = Visibility.Collapsed;

            PlayWifiSound();
        }

        void PlayWifiSound()
        {
            WifiSound.Stop();
            WifiSound.Source = new Uri("ms-appx:///Assets/wifi.mp3");
            WifiSound.Play();
        }

        private void GameTimer_Tick(object sender, object e)
        {
            timeLeft--;
            TimeText.Text = "Temps : " + timeLeft;

            MoveWifi();

            if (timeLeft <= 0)
            {
                StopGame();
            }
        }

        void StopGame()
        {
            gameTimer.Stop();

            WifiButton.IsEnabled = false;
            GoldenWifi.IsEnabled = false;

            ScoreText.Text = "Indisponible";
            TimeText.Text = "Indisponible";
            HighScoreText.Text = "Indisponible";

            WifiButton.Content = "❌";
            GoldenWifi.Visibility = Visibility.Collapsed;

            if (score > highScore)
            {
                highScore = score;
                ApplicationData.Current.LocalSettings.Values["record"] = highScore;
            }
            ApplicationData.Current.LocalSettings.Values["lastScore"] = score;

            // navigation vers EndPage
            Frame.Navigate(typeof(EndPage));
        }

        void LoadHighScore()
        {
            if (ApplicationData.Current.LocalSettings.Values["record"] != null)
            {
                highScore = (int)ApplicationData.Current.LocalSettings.Values["record"];
                HighScoreText.Text = "Record : " + highScore;
            }
        }
    }
}
