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

// The Blank Page item template is documented at http://go.microsoft.com/fwlink/?LinkId=234238

namespace AylanWifiGame
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class EndPage : Page
    {
        public EndPage()
        {
            this.InitializeComponent();

            LoadFinalScore();
        }

        void LoadFinalScore()
        {
            int lastScore = 0;
            if (ApplicationData.Current.LocalSettings.Values["lastScore"] != null)
            {
                lastScore = (int)ApplicationData.Current.LocalSettings.Values["lastScore"];
            }

            FinalScoreText.Text = "Score final : " + lastScore;

            // Tu peux ici ajouter la motivation de toute la famille / Mourad
            // Déjà incluse dans le XAML
        }

        private void ReplayButton_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(MainPage));
        }
    }
}
