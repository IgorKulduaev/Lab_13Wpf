using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Lab_FootballClub.Model
{
    public class Footballer : INotifyPropertyChanged
    {
        private string? _lastName;
        public string LastName
        {
            get => _lastName ?? "";
            set { _lastName = value; OnPropertyChanged(); }
        }

        private string? _position;
        public string Position
        {
            get => _position ?? "";
            set { _position = value; OnPropertyChanged(); }
        }

        private int _age;
        public int Age
        {
            get => _age;
            set { _age = value; OnPropertyChanged(); }
        }

        private int _gamesPlayed;
        public int GamesPlayed
        {
            get => _gamesPlayed;
            set { _gamesPlayed = value; OnPropertyChanged(); }
        }

        private ObservableCollection<GameMatch> _matches = new();
        public ObservableCollection<GameMatch> Matches
        {
            get => _matches;
            set { _matches = value; OnPropertyChanged(); }
        }

        public int TotalGoals => Matches.Sum(m => m.Goals);

        public int Last5GamesGoals => Matches
            .OrderByDescending(m => m.Date)
            .Take(5)
            .Sum(m => m.Goals);

        public bool IsForward => Position.ToLower() == "форвард" || Position.ToLower() == "forward";

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}