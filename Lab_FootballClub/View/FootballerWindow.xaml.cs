using Lab_FootballClub.Model;
using System;
using System.Windows;

namespace Lab_FootballClub.View
{
    public partial class FootballerWindow : Window
    {
        public Footballer Footballer { get; private set; }

        public FootballerWindow(Footballer footballer)
        {
            InitializeComponent();
            Footballer = footballer;
            DataContext = Footballer;
        }

        private void AddMatch_Click(object sender, RoutedEventArgs e)
        {
            if (DateTime.TryParse(MatchDate.Text, out var date) &&
                int.TryParse(MatchGoals.Text, out var goals))
            {
                Footballer.Matches.Add(new GameMatch { Date = date, Goals = goals });
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}