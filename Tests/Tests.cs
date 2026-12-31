using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace Motio {
 partial class Shell {
    internal void Sample(int step){
        if(step<=2){
            tab=step;sequence=new System.Collections.Generic.List<Step>{new Step{Key="Ctrl + A"},new Step{Mouse=0,Fixed=true,X=450,Y=380}};
            Open(3);
        }else if(step==3){Open(0);Welcome();}
        else{Dismiss();Width=1270;Height=720;Open(0);}
    }
 }
 static partial class Tests {
    public static void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine("OK "+label);}
    static void Shot(Shell shell,string name){
        shell.UpdateLayout();
        var surface=new RenderTargetBitmap((int)shell.Width,(int)shell.Height,96,96,PixelFormats.Pbgra32);
        surface.Render((UIElement)shell.Content);
        var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(surface));
        using(var file=File.Create("bin/"+name+".png"))png.Save(file);
    }
    static partial void EngineTests();
    [STAThread] public static int Main(){
        try{
            EngineTests();
            var seen=new System.Collections.Generic.List<string>();
            Output.Observe=(type,code,flags)=>seen.Add(type+"/"+code+"/"+flags);
            var sink=new Output();sink.Down(new Step{Key="Ctrl + A"});sink.Release();
            sink.Down(new Step{Mouse=4});sink.Release();
            Check(string.Join(" ",seen)=="1/17/0 1/65/0 1/65/2 1/17/2 0/2/128 0/2/256","ordem dos eventos nativos de tecla e mouse lateral");
            var app=new Application();var s=new Shell(true);
            s.ShowInTaskbar=false;s.ShowActivated=false;s.Opacity=0;s.Show();
            using(var keys=new Hotkeys(new System.Windows.Interop.WindowInteropHelper(s).Handle,i=>{})){
                Console.WriteLine("F8: "+keys.Safe+" "+System.Runtime.InteropServices.Marshal.GetLastWin32Error());
                for(int i=0;i<3;i++){string hk=new Preferences().Shortcuts[i];Console.WriteLine(hk+" "+keys.Bind(i,hk)+" "+System.Runtime.InteropServices.Marshal.GetLastWin32Error());}
            }
            Shot(s,"inicio");
            s.Theme(1);Shot(s,"escuro");
            for(int i=1;i<=5;i++){s.Open(i);Shot(s,"tela"+i);}
            s.Width=s.MinWidth;s.Height=s.MinHeight;s.Theme(0);
            for(int i=5;i>=0;i--){s.Open(i);Shot(s,"menor"+i);}
            s.Sample(1);Shot(s,"editor");s.Sample(2);Shot(s,"play");s.Sample(3);Shot(s,"intro");s.Sample(4);Shot(s,"wide");
            s.Close();app.Shutdown();Check(true,"temas e dimensões");return 0;
        }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
    }
 }
}
