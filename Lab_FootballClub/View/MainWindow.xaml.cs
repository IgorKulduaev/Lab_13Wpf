using System.Windows;

namespace Lab_FootballClub.View
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new Lab_FootballClub.ViewModel.MainViewModel(this);
        }
    }
}