using Acr.UserDialogs;
using Android.Runtime;
using Microsoft.Maui.ApplicationModel;

namespace AndroidMediaPicker;

[Application(Name = "AndroidMediaPicker.App", Label = "AndroidMediaPicker")]
public class MainApplication : Application
{
    public MainApplication(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
     {
    //     UserDialogs.Init(this);
    //     Platform.Init(this);
    }
}