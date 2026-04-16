using CommunityToolkit.Mvvm.Input;
using System.Windows.Input;

namespace PopupmenuSample;

public partial class MenuContainer : ContentView
{
    public static readonly BindableProperty ItemListProperty =
        BindableProperty.Create(nameof(ItemList), typeof(List<string>), typeof(MenuContainer));

    public static readonly BindableProperty SelectCommandProperty =
        BindableProperty.Create(nameof(SelectCommand), typeof(AsyncRelayCommand<string>), typeof(MenuContainer), default(AsyncRelayCommand<string>));

    public static readonly BindableProperty XAxisProperty =
        BindableProperty.Create(nameof(XAxis), typeof(double), typeof(MenuContainer), 215.0);

    public static readonly BindableProperty YAxisProperty =
        BindableProperty.Create(nameof(YAxis), typeof(double), typeof(MenuContainer), 198.0);

    public static readonly BindableProperty PositionByCoordinatesProperty =
        BindableProperty.Create(nameof(PositionByCoordinates), typeof(bool), typeof(MenuContainer), false);

    public static readonly BindableProperty RelativeViewProperty =
        BindableProperty.Create(nameof(RelativeView), typeof(View), typeof(MenuContainer), null);


    public List<string> ItemList
    {
        get => (List<string>)GetValue(ItemListProperty);
        set => SetValue(ItemListProperty, value);
    }

    public AsyncRelayCommand<string> SelectCommand
    {
        get => (AsyncRelayCommand<string>)GetValue(SelectCommandProperty);
        set => SetValue(SelectCommandProperty, value);
    }

    public double XAxis
    {
        get => (double)GetValue(XAxisProperty);
        set => SetValue(XAxisProperty, value);
    }

    public double YAxis
    {
        get => (double)GetValue(YAxisProperty);
        set => SetValue(YAxisProperty, value);
    }

    public bool PositionByCoordinates
    {
        get => (bool)GetValue(PositionByCoordinatesProperty);
        set => SetValue(PositionByCoordinatesProperty, value);
    }

    public View RelativeView
    {
        get => (View)GetValue(RelativeViewProperty);
        set => SetValue(RelativeViewProperty, value);
    }

    private ICommand? _internalSelectCommand;

    ///<summary>Closes the popup immediately then delegates to the bound SelectCommand.</summary>
    public ICommand InternalSelectCommand => _internalSelectCommand ??= new Command<string>(item =>
    {
        sfPopup.Dismiss();
        SelectCommand?.Execute(item);
    });

    public MenuContainer()
    {
        InitializeComponent();
    }

    internal void Open()
    {
        if (!PositionByCoordinates)
            sfPopup.ShowRelativeToView(RelativeView, Syncfusion.Maui.Toolkit.Popup.PopupRelativePosition.AlignBottom, -90, 0);
        else
            sfPopup.Show(XAxis, YAxis);
    }
}