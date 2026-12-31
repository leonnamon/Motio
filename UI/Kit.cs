using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Reflection;
using System.Collections.Generic;
using System.Linq;

namespace Motio {
 partial class Shell : Window {
    Preferences cfg=new Preferences();
    bool dark;
    string ink,sub,baseBg,white,tint,edge,accent,accent2;
    string[] cards,ends;
    static Brush B(string c){return (Brush)new BrushConverter().ConvertFromString(c);}
    static Brush Fade(string a,string b){
        return new LinearGradientBrush(((SolidColorBrush)B(a)).Color,((SolidColorBrush)B(b)).Color,42);
    }
    void Palette(){
        dark=cfg.Theme==1 || cfg.Theme==2 && Platform.Dark;
        ink=dark?"#F3F5FF":"#14275F"; sub=dark?"#BBC3E2":"#4C5E88"; baseBg=dark?"#14172B":"#F6F7FF";
        white=dark?"#20243C":"#FFFFFF"; tint=dark?"#30395F":"#E7ECFF"; edge=dark?"#3A4364":"#DFE5F8";
        accent=dark?"#A6B3FF":"#354FC6"; accent2=dark?"#8262F2":"#456BF0";
        cards=dark?new[]{"#243E80","#493684","#254D58"}:new[]{"#CBE7FF","#E1D7FF","#C7F4ED"};
        ends=dark?new[]{"#212F52","#302959","#203647"}:new[]{"#E2EFFF","#EEEAFF","#E1F8F6"};
        Background=B(baseBg); Foreground=B(ink);
    }
    static void MarginOf(FrameworkElement f,double top=0,double right=0,double bottom=0,double left=0){
        f.Margin=new Thickness(left,top,right,bottom);
    }
    static Grid GridOf(string widths="*",string heights="*"){
        Grid g=new Grid();
        Func<string,GridLength> size=s=>s=="a"?GridLength.Auto:s=="*"?new GridLength(1,GridUnitType.Star):new GridLength(double.Parse(s));
        foreach(var s in widths.Split(' '))g.ColumnDefinitions.Add(new ColumnDefinition{Width=size(s)});
        foreach(var s in heights.Split(' '))g.RowDefinitions.Add(new RowDefinition{Height=size(s)});
        return g;
    }
    static T Put<T>(Panel p,T v,int x=0,int y=0) where T:UIElement {
        Grid.SetColumn(v,x);Grid.SetRow(v,y);p.Children.Add(v);return v;
    }
    static StackPanel Col(params UIElement[] children){
        var p=new StackPanel(); foreach(var i in children) if(i!=null) Put(p,i);return p;
    }
    static StackPanel Row(params UIElement[] children){
        var p=Col(children);p.Orientation=Orientation.Horizontal;return p;
    }
    static void Middle(FrameworkElement f){f.VerticalAlignment=VerticalAlignment.Center;}
    static void Center(FrameworkElement f){f.HorizontalAlignment=HorizontalAlignment.Center; Middle(f);}
    TextBlock Txt(string s,double size=15,bool bold=false,string color=null){
        return new TextBlock{Text=s,FontSize=size,FontWeight=bold?FontWeights.Bold:FontWeights.Normal,
            Foreground=B(color??ink),VerticalAlignment=VerticalAlignment.Center,TextWrapping=TextWrapping.Wrap};
    }
    TextBlock Ico(string s,double size=20,string color=null){
        var t=Txt(s,size,false,color??accent);t.FontFamily=new FontFamily("Segoe MDL2 Assets"); t.TextWrapping=TextWrapping.NoWrap;return t;
    }
    Border Box(UIElement content,string color=null,double pad=16,double radius=18,bool stroke=true){
        return new Border{Child=content,Background=B(color??white),Padding=new Thickness(pad),CornerRadius=new CornerRadius(radius),
            BorderBrush=B(edge),BorderThickness=new Thickness(stroke?1:0)};
    }
    const string ns="http://schemas.microsoft.com/winfx/2006/xaml/presentation";
    static ControlTemplate btnTemplate=(ControlTemplate)XamlReader.Parse(
        "<ControlTemplate xmlns='"+ns+"' TargetType='Button'><Border x:Name='face' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' Background='{TemplateBinding Background}' CornerRadius='12' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}' Padding='{TemplateBinding Padding}'><ContentPresenter HorizontalAlignment='{TemplateBinding HorizontalContentAlignment}' VerticalAlignment='Center'/></Border><ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter Property='Opacity' Value='0.80'/></Trigger><Trigger Property='IsPressed' Value='True'><Setter Property='Opacity' Value='0.62'/></Trigger><Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='0.49'/></Trigger></ControlTemplate.Triggers></ControlTemplate>");
    Button Btn(object text,Action click,bool primary=false,string tip=null){
        var b=new Button{Content=text,Template=btnTemplate,FontWeight=FontWeights.SemiBold,Cursor=Cursors.Hand,
            Background=primary?Fade(dark?"#516CF7":"#377BFA",accent2):B(white),Foreground=B(primary?"White":ink),
            BorderBrush=B(edge),BorderThickness=new Thickness(primary?0:1),MinHeight=39,Padding=new Thickness(14,7,14,7),ToolTip=tip};
        b.Click+=delegate{click();};return b;
    }
    Button Flat(object txt,Action act,string tip,bool selected=false){
        var b=Btn(txt,act,false,tip); b.Background=B(selected?tint:"Transparent"); b.BorderThickness=new Thickness(0);
        b.Foreground=B(selected?accent:ink);b.Padding=new Thickness(10,6,10,6);return b;
    }
    static BitmapSource[] poses=new BitmapSource[6];
    static BitmapSource Pose(int n){
        if(poses[n]==null){
            var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Mia");
            using(stream){
                var sheet=BitmapFrame.Create(stream,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad);
                for(int j=0;j<6;j++){
                    var frame=new CroppedBitmap(sheet,new Int32Rect(j%3*512,j/3*512+46,512,427));
                    frame.Freeze();poses[j]=frame;
                }
            }
        }
        return poses[n];
    }
    void Loop(Animatable a,DependencyProperty prop,double start,double end,double seconds){
        if(cfg.Motion==0||preview)return;
        var d=new DoubleAnimation(start,end,TimeSpan.FromSeconds(seconds*(cfg.Motion==1?1.65:1))){
            AutoReverse=true,RepeatBehavior=RepeatBehavior.Forever,EasingFunction=new SineEase{EasingMode=EasingMode.EaseInOut}};
        a.BeginAnimation(prop,d);
    }
    Image Mia(int pose,double height,bool active=false){
        var im=new Image{Source=Pose(pose),Height=height,Stretch=Stretch.Uniform,RenderTransformOrigin=new Point(.5,1)};
        RenderOptions.SetBitmapScalingMode(im,BitmapScalingMode.HighQuality);
        var parts=new TransformGroup(); im.RenderTransform=parts;
        var slide=new TranslateTransform(); var turn=new RotateTransform();parts.Children.Add(turn);parts.Children.Add(slide);
        if(active && pose==3) Loop(turn,RotateTransform.AngleProperty,-6,6,.45);
        else if(active && (pose==1||pose==2)) Loop(turn,RotateTransform.AngleProperty,pose==1?-1:-2,pose==1?2.8:2,.14);
        else if(active && pose==5) Loop(turn,RotateTransform.AngleProperty,-4,4,.26);
        Loop(slide,TranslateTransform.YProperty,0,active?4:2.5,active?.18:1.7);
        return im;
    }
    static ScrollViewer Scroll(UIElement content){return new ScrollViewer{Content=content,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};}
 }
}
