using Android.App;
using Android.Content.PM;
using Android.OS;
using AndroidX.Activity;
using PopupmenuSample.Platforms.Android;

namespace PopupmenuSample
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            var callback = new BackPressHandler(this);
            OnBackPressedDispatcher.AddCallback(this, callback);
            OnBackPressedDispatcher.AddCallback(this, new DebugBackPressedCallback(true));
        }

        private class DebugBackPressedCallback : OnBackPressedCallback
        {
            public DebugBackPressedCallback(bool enabled) : base(enabled)
            {
            }

            public override void HandleOnBackPressed()
            {
                System.Diagnostics.Debug.WriteLine("ANDROID BACK BUTTON PRESSED");
            }
        }

    }
}
