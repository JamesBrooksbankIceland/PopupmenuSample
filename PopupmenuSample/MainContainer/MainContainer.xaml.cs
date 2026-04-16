namespace PopupmenuSample.MainContainer;

[ContentProperty(nameof(Contents))]
public partial class MainContainer : ContentView
{
    public static readonly BindableProperty ContentsProperty = BindableProperty.Create(nameof(Contents), typeof(View), typeof(MainContainer), null, propertyChanged: (b, o, n) =>
    {
        ((MainContainer)b).MainContainerContent.Children.Add((View)n);
    });

    public View Contents
    {
        get { return (View)GetValue(ContentsProperty); }
        set { SetValue(ContentsProperty, value); }
    }

    public static readonly BindableProperty ActivityBackgroundProperty = BindableProperty.Create(nameof(ActivityBackground), typeof(Color), typeof(MainContainer), Color.FromArgb("#AAdfdfdf"), propertyChanged: (b, o, n) =>
    {
        ((MainContainer)b).ActivityContainer.BackgroundColor = (Color)n;
    });

    public Color ActivityBackground
    {
        get { return (Color)GetValue(ActivityBackgroundProperty); }
        set { SetValue(ActivityBackgroundProperty, value); }
    }

    public static readonly BindableProperty IsBusyProperty = BindableProperty.Create(nameof(IsBusy), typeof(bool), typeof(MainContainer), false, BindingMode.OneWay, propertyChanged: (b, o, n) =>
    {
        var control = (MainContainer)b;
        bool isBusy = (bool)n;

        control.ActivityContainer.IsVisible = isBusy;
        control.MainContainerContent.InputTransparent = isBusy;
    });

    //private List<TabDataTemplate> _tabContents = new List<TabDataTemplate>();
    public bool IsBusy
    {
        get
        {
            return (bool)base.GetValue(IsBusyProperty);
        }
        set
        {
            SetValue(IsBusyProperty, value);
        }
    }

    public static readonly BindableProperty EnableConnectivityBannerProperty =
        BindableProperty.Create(nameof(EnableConnectivityBanner), typeof(bool), typeof(MainContainer), true, BindingMode.OneWay, propertyChanged: (b, o, n) =>
    {
        if (!(bool)n)
        {
            ((MainContainer)b).ConnectivityStatusBanner.IsVisible = false;
        }
    });

    public bool EnableConnectivityBanner
    {
        get
        {
            return (bool)base.GetValue(EnableConnectivityBannerProperty);
        }
        set
        {
            SetValue(EnableConnectivityBannerProperty, value);
        }
    }

    //private IConnectivityHelper? _connectivityHelper = null;

    public MainContainer()
    {
        InitializeComponent();
        ActivityContainer.BackgroundColor = ActivityBackground;
        //_connectivityHelper = Helpers.ServiceProvider.GetService<IConnectivityHelper>();
        InitialCheck();
        //Connectivity.ConnectivityChanged += Connectivity_ConnectivityChanged;
    }

    public void OnAppearing()
    {
        //if (EnableConnectivityBanner)
        //{
        //    if (_connectivityHelper != null)
        //    {
        //        _connectivityHelper.NetworkConnectionRestored += _connectivityHelper_NetworkConnectionRestored;
        //        _connectivityHelper.NetworkConnectionDown += _connectivityHelper_NetworkConnectionDown;
        //    }
        //}
    }

    //private void _connectivityHelper_NetworkConnectionRestored()
    //{
    //    MainThread.BeginInvokeOnMainThread(() =>
    //    {
    //        UpdateConnectivityStatus();
    //    });
    //}

    //private void _connectivityHelper_NetworkConnectionDown()
    //{
    //    MainThread.BeginInvokeOnMainThread(() =>
    //    {
    //        UpdateConnectivityStatus();
    //    });
    //}

    public void OnDisappearing()
    {
        if (EnableConnectivityBanner)
        {
            //if (_connectivityHelper != null)
            //{
            //    _connectivityHelper.NetworkConnectionRestored -= _connectivityHelper_NetworkConnectionRestored;
            //    _connectivityHelper.NetworkConnectionDown -= _connectivityHelper_NetworkConnectionDown;
            //}
        }
    }

    private void CheckInternetConnectivity()
    {
        if (EnableConnectivityBanner)
        {
            UpdateConnectivityStatus();
        }
        else
        {
            //ConnectivityStatusBanner.IsVisible = false;
        }
    }

    private void InitialCheck()
    {
        //if (_connectivityHelper != null)
        //{
        //    if (!_connectivityHelper.IsInternetConnected)
        //    {
        //        ConnectivityStatusBanner.Text = "No Internet Connection Available";
        //        ConnectivityStatusBanner.BackgroundColor = Color.FromArgb("#FFD21237");
        //    }
        //}
    }

    private void UpdateConnectivityStatus()
    {
        if (EnableConnectivityBanner)
        {
            //if (_connectivityHelper != null)
            //{
            //    ConnectivityStatusBanner.IsVisible = true;
            //    if (_connectivityHelper.IsInternetConnected)
            //    {
            //        ConnectivityStatusBanner.Text = "Internet Connection Established";
            //        ConnectivityStatusBanner.BackgroundColor = Colors.ForestGreen;
            //        HideConnectivityBanner().SafeFireAndForget();
            //    }
            //    else
            //    {
            //        ConnectivityStatusBanner.Text = "No Internet Connection Available";
            //        ConnectivityStatusBanner.BackgroundColor = Color.FromArgb("#FFD21237");
            //    }
            //}
            //else
            //{
            //    HideConnectivityBanner().SafeFireAndForget();
            //}
        }
    }

    private async Task HideConnectivityBanner()
    {
        await Task.Delay(2000);
        //ConnectivityStatusBanner.IsVisible = false;
    }
}