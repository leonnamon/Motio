using Microsoft.Win32;
namespace Motio {
 static partial class Platform {
    public static bool Dark {
        get {return (int)Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize","AppsUseLightTheme",1)==0;}
    }
 }
}
