using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace Motio {
 partial class Shell {
    // Medidas no espaço da pose, depois de retirar as margens verticais.
    FrameworkElement PortraitArt(int pose,bool playing){
        var art=new Canvas{Width=512,Height=427};
        var image=Put(art,Mia(pose,427,playing));image.Width=512;
        if(playing&&cfg.Motion!=0){
            if(pose==1)Tap(art,87,367,0);
            if(pose==2){Tap(art,169,386,0);Tap(art,318,386,200);}
            if(pose==5){
                var dot=Put(art,new Ellipse{Width=42,Height=42,Fill=B("#FF426C"),Stroke=B("#FFFFFF"),StrokeThickness=5});
                Canvas.SetLeft(dot,414);Canvas.SetTop(dot,78);
                var pulse=new ScaleTransform();dot.RenderTransform=pulse;dot.RenderTransformOrigin=new Point(.5,.5);
                Loop(pulse,ScaleTransform.ScaleXProperty,.77,1.14,.43);
                Loop(pulse,ScaleTransform.ScaleYProperty,.77,1.14,.43);
            }
        }
        return new Viewbox{Child=art,Height=182,Stretch=Stretch.Uniform};
    }
    void Tap(Canvas art,double x,double y,int delay){
        var ring=Put(art,new Ellipse{Width=76,Height=76,Stroke=B("#FFAC35"),StrokeThickness=7,Fill=B("#42FFBD52")});
        Canvas.SetLeft(ring,x-38);Canvas.SetTop(ring,y-38);
        var scale=new ScaleTransform();ring.RenderTransform=scale;ring.RenderTransformOrigin=new Point(.5,.5);
        var span=TimeSpan.FromMilliseconds(cfg.Motion==1?700:400);
        var pulse=new DoubleAnimation(.16,1.12,span){BeginTime=TimeSpan.FromMilliseconds(delay),RepeatBehavior=RepeatBehavior.Forever};
        scale.BeginAnimation(ScaleTransform.ScaleXProperty,pulse);scale.BeginAnimation(ScaleTransform.ScaleYProperty,pulse);
        ring.Opacity=0;ring.BeginAnimation(OpacityProperty,new DoubleAnimation(1,0,span){BeginTime=pulse.BeginTime,RepeatBehavior=RepeatBehavior.Forever});
    }
 }
}
