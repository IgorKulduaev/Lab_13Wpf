using Lab_FootballClub.Command;
using Lab_FootballClub.Model;
using Lab_FootballClub.View;
using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;

namespace Lab_FootballClub.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private MainWindow _mainWindow;
        private string? _filePath;

        private ObservableCollection<Footballer> _footballers = new();
        public ObservableCollection<Footballer> Footballers
        {
            get => _footballers;
            set { _footballers = value; OnPropertyChanged(); UpdateBestForward(); }
        }

        private Footballer? _selectedFootballer;
        public Footballer? SelectedFootballer
        {
            get => _selectedFootballer;
            set { _selectedFootballer = value; OnPropertyChanged(); }
        }

        private Footballer? _bestForward;
        public Footballer? BestForward
        {
            get => _bestForward;
            set { _bestForward = value; OnPropertyChanged(); }
        }

        public bool HasBestForward => BestForward != null;

        public MainViewModel(MainWindow mainWindow)
        {
            _mainWindow = mainWindow;
            _mainWindow.Title = "Футбольный клуб";
        }

        private void UpdateBestForward()
        {
            BestForward = Footballers
                .Where(f => f.IsForward && f.Matches.Count > 0)
                .OrderByDescending(f => f.Last5GamesGoals)
                .FirstOrDefault();
            OnPropertyChanged(nameof(HasBestForward));
        }

        #region Commands

        private RelayCommand? _addCommand;
        public RelayCommand AddCommand => _addCommand ??= new RelayCommand(obj =>
        {
            var window = new FootballerWindow(new Footballer());
            window.Title = "Добавить футболиста";
            if (window.ShowDialog() == true)
            {
                Footballers.Add(window.Footballer);
                UpdateBestForward();
            }
        });

        private RelayCommand? _editCommand;
        public RelayCommand EditCommand => _editCommand ??= new RelayCommand(obj =>
        {
            if (obj is Footballer footballer)
            {
                var window = new FootballerWindow(footballer);
                window.Title = "Редактировать футболиста";
                if (window.ShowDialog() == true)
                {
                    int index = Footballers.IndexOf(footballer);
                    Footballers[index] = window.Footballer;
                    SelectedFootballer = window.Footballer;
                    UpdateBestForward();
                }
            }
        });

        private RelayCommand? _deleteCommand;
        public RelayCommand DeleteCommand => _deleteCommand ??= new RelayCommand(obj =>
        {
            if (obj is Footballer footballer)
            {
                if (MessageBox.Show("Удалить футболиста?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    Footballers.Remove(footballer);
                    UpdateBestForward();
                }
            }
        });

        private RelayCommand? _saveAsCommand;
        public RelayCommand SaveAsCommand => _saveAsCommand ??= new RelayCommand(obj =>
        {
            var dialog = new SaveFileDialog { Filter = "Data files|*.dat|All files|*.*" };
            if (dialog.ShowDialog() == true)
            {
                _filePath = dialog.FileName;
                SaveToFile(_filePath);
            }
        });

        private RelayCommand? _saveCommand;
        public RelayCommand SaveCommand => _saveCommand ??= new RelayCommand(obj =>
        {
            if (_filePath == null)
            {
                var dialog = new SaveFileDialog { Filter = "Data files|*.dat|All files|*.*" };
                if (dialog.ShowDialog() == true) _filePath = dialog.FileName;
                else return;
            }
            SaveToFile(_filePath);
        });

        private RelayCommand? _openCommand;
        public RelayCommand OpenCommand => _openCommand ??= new RelayCommand(obj =>
        {
            var dialog = new OpenFileDialog { Filter = "Data files|*.dat|All files|*.*" };
            if (dialog.ShowDialog() == true)
            {
                _filePath = dialog.FileName;
                LoadFromFile(_filePath);
            }
        });

        private RelayCommand? _exitCommand;
        public RelayCommand ExitCommand => _exitCommand ??= new RelayCommand(obj =>
        {
            if (MessageBox.Show("Сохранить изменения?", "Выход",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                SaveCommand.Execute(null);
            }
            _mainWindow.Close();
        });

        #endregion

        private void SaveToFile(string path)
        {
            using var writer = new BinaryWriter(File.Open(path, FileMode.Create));
            writer.Write(Footballers.Count);
            foreach (var f in Footballers)
            {
                writer.Write(f.LastName);
                writer.Write(f.Position);
                writer.Write(f.Age);
                writer.Write(f.GamesPlayed);
                writer.Write(f.Matches.Count);
                foreach (var m in f.Matches)
                {
                    writer.Write(m.Date.ToBinary());
                    writer.Write(m.Goals);
                }
            }
            MessageBox.Show("Сохранено!");
        }

        private void LoadFromFile(string path)
        {
            Footballers.Clear();
            using var reader = new BinaryReader(File.Open(path, FileMode.Open));
            int count = reader.ReadInt32();
            for (int i = 0; i < count; i++)
            {
                var f = new Footballer
                {
                    LastName = reader.ReadString(),
                    Position = reader.ReadString(),
                    Age = reader.ReadInt32(),
                    GamesPlayed = reader.ReadInt32()
                };
                int matchCount = reader.ReadInt32();
                for (int j = 0; j < matchCount; j++)
                {
                    f.Matches.Add(new GameMatch
                    {
                        Date = DateTime.FromBinary(reader.ReadInt64()),
                        Goals = reader.ReadInt32()
                    });
                }
                Footballers.Add(f);
            }
            UpdateBestForward();
            MessageBox.Show("Загружено!");
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}