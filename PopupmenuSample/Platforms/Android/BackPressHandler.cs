using Android.App;
using Android.Widget;
using AndroidX.Activity;

namespace PopupmenuSample.Platforms.Android
{
    public class BackPressHandler : OnBackPressedCallback
    {
        private readonly Activity activity;
        private long lastBackPressed;

        public BackPressHandler(Activity activity) : base(true)
        {
            this.activity = activity;
        }

        public override void HandleOnBackPressed()
        {

            var currentPage = Microsoft.Maui.Controls.Application.Current?.MainPage?.Navigation?.NavigationStack?.LastOrDefault();

            if (currentPage is null)
                currentPage = Shell.Current.CurrentPage;

            if (currentPage is IHandleBack backHandler && backHandler.OnBackPressed())
            {
                // Back press handled by the page
                return;
            }


            var navigation = Microsoft.Maui.Controls.Application.Current?.MainPage?.Navigation;

            if (navigation is not null &&
            navigation.NavigationStack.Count <= 1 &&
            navigation.ModalStack.Count <= 0)
            {
                const int delay = 2000;
                long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

                if (lastBackPressed + delay > now)
                {
                    activity.FinishAndRemoveTask();
                    Java.Lang.JavaSystem.Exit(0);
                }
                else
                {
                    Toast.MakeText(activity, "Press back again to exit", ToastLength.Short)?.Show();
                    lastBackPressed = now;
                }
            }
            else
            {
                navigation?.PopAsync();
            }
        }
    }
}
