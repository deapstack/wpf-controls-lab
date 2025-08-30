using System.Windows.Controls;

namespace WpfApp1.View.UserControls
{
    public partial class FormTextBox : UserControl
    {
        public FormTextBox()
        {
            InitializeComponent();
        }

        private string placeHolder;

        public string PlaceHolder
        {
            get { return placeHolder; }
            set 
            { 
                placeHolder = value; 
                tbPlaceHolder.Text = placeHolder;
            }
        }

        private void txtInput_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtInput.Text))
            {
                tbPlaceHolder.Visibility = System.Windows.Visibility.Visible;
            }
            else
                tbPlaceHolder.Visibility = System.Windows.Visibility.Hidden;
        }
    }
}
