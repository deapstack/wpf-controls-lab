using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace WpfApp1
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        bool runningApp = false;
        public MainWindow()
        {
            DataContext = this;
            InitializeComponent();            
        }

        private string _boundText;

        public event PropertyChangedEventHandler? PropertyChanged;

        public string BoundText
        {
            get { return _boundText; }
            set 
            { 
                _boundText = value;
                OnPropertyChanged();
            }
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void btnSend_Click(object sender, RoutedEventArgs e)
        {
            BoundText = "Set From Code";
        }

        private void btnDialog_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult msgBoxReturn = MessageBox.Show("Hello there!", "Hello", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}