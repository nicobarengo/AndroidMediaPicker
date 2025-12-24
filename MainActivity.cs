using _Microsoft.Android.Resource.Designer;
using Acr.UserDialogs;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Media;

namespace AndroidMediaPicker;

[Activity(Label = "@string/app_name", MainLauncher = true)]
public class MainActivity : Activity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        UserDialogs.Init(this);
        Platform.Init(this.Application);
        
        base.OnCreate(savedInstanceState);
        
        SetContentView(ResourceConstant.Layout.activity_main);
        
        var pickImageButton = FindViewById<Button>(ResourceConstant.Id.pickImageButton);
        pickImageButton.Click += async (sender, args) =>
        {
            try
            {
                var result = await MediaPicker.PickPhotosAsync(new MediaPickerOptions
                {
                    Title = "Select a Photo", SelectionLimit = 1
                });
            }
            catch (Exception e)
            {
                UserDialogs.Instance.Alert(e.Message + "\n" + e.StackTrace);
                throw;
            }
        };
    }
}