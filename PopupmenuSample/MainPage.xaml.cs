using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PopupmenuSample
{
    public partial class MainPage : ContentPage, IHandleBack
    {
        private List<string>? _meatballMenuReasons;

        public List<string> MeatballMenuReasons
        {
            get => _meatballMenuReasons ??= new List<string>
            {
                "Reason 1",
                "Reason 2",
                "Reason 3",
                "Reason 4",
                "Reason 5"
            };
            set
            {
                _meatballMenuReasons = value;
                OnPropertyChanged(nameof(MeatballMenuReasons));
            }
        }

        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
        }

        public bool OnBackPressed()
        {
            return true;
        }

        private void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
        {

        }

        private void SfButton_Clicked(object sender, EventArgs e)
        {
            MeatballMenu.Open();
        }

        [RelayCommand]
        public async Task Select(string? item)
        {
            Console.Write("TEST");
        }
    }
}
