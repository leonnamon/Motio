using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Controls.Primitives;
using System.Collections.Generic;
using System.Windows.Threading;
namespace Motio {
 partial class Shell {
    readonly List<Func<bool>> validations=new List<Func<bool>>();
    void Info(string msg){MessageBox.Show(this,msg,"MOTIO",MessageBoxButton.OK,MessageBoxImage.Information);}
    bool Confirm(string msg){return MessageBox.Show(this,msg,"MOTIO",MessageBoxButton.YesNo,MessageBoxImage.Question)==MessageBoxResult.Yes;}
    TextBlock LabelOf(string s){var t=Txt(s,14,true);MarginOf(t,12,0,7);return t;}
    TextBlock Note(string s){var t=Txt(s,13,false,sub);MarginOf(t,6,0,5);return t;}
    Grid Split(params UIElement[] elements){
        var g=GridOf(string.Join(" ",elements.Select(x=>"*")));
        for(int i=0;i<elements.Length;i++){var e=Put(g,(FrameworkElement)elements[i],i);MarginOf(e,0,i==elements.Length-1?0:4,0,i==0?0:4);}
        return g;
    }
    Grid Seg(string[] choices,int index,Action<int> set){
        return Split(choices.Select((s,i)=>{
            var b=Btn(s,()=>{set(i);Draw();},index==i);b.FontSize=choices.Length>5?11.5:13;b.Padding=new Thickness(2,6,2,6);b.MinHeight=35;return b;
        }).ToArray());
    }
    TextBox Field(string val,Action<string> changed){
        var t=new TextBox{Text=val,Background=B(baseBg),Foreground=B(ink),CaretBrush=B(ink),BorderThickness=new Thickness(1),BorderBrush=B(edge),
           Padding=new Thickness(9,6,9,6),VerticalContentAlignment=VerticalAlignment.Center,MinHeight=36};
        t.TextChanged+=delegate{changed(t.Text);};return t;
    }
    TextBox Num(int value,int min,int max,Action<int> set){
        var t=Field(value.ToString(),s=>{int n;if(int.TryParse(s,out n)&&n>=min&&n<=max)set(n);});
        Func<bool> valid=()=>{int n;return int.TryParse(t.Text,out n)&&n>=min&&n<=max;};
        t.ToolTip=min+" a "+max;
        t.TextChanged+=delegate{t.BorderBrush=B(valid()?edge:"#EF496B");};
        validations.Add(valid);return t;
    }
    bool Valid(){if(validations.Any(x=>!x())){Info("Corrija os campos marcados. Passe o mouse sobre um campo para ver os limites.");return false;}return true;}
    Button MenuButton(string caption,IEnumerable<string> choices,Action<int> selected){
        var b=Btn(caption+"   ⌄",()=>{});b.Padding=new Thickness(7,6,7,6);b.ToolTip=caption; var m=new ContextMenu{Background=B(white),Foreground=B(ink),BorderBrush=B(edge),MaxHeight=350};
        int n=0;
        foreach(var s in choices){
            int j=n++;var item=new MenuItem{Header=s,Foreground=B(ink),Background=B(white)};
            item.Click+=delegate{selected(j);Draw();};m.Items.Add(item);
        }
        b.Click+=delegate{m.PlacementTarget=b;m.Placement=PlacementMode.Bottom;m.IsOpen=true;};return b;
    }
    void Section(Grid host,string name,string desc,UIElement content,UIElement footer=null){
        var g=Put(host,GridOf("*","a * a"));
        var heading=Put(g,Col(Txt(name,29,true),Note(desc)));MarginOf(heading,0,0,12);
        Put(g,content,0,1);
        if(footer!=null){var f=Put(g,footer,0,2);MarginOf((FrameworkElement)f,14);}
    }
    void Modal(string title,UIElement body){
        var pane=Col(Txt(title,20,true),body);var dialog=Box(pane,white,26,21);
        dialog.MaxWidth=460;dialog.MaxHeight=490;Center(dialog);
        var overlay=GridOf();overlay.Background=B("#980D1632");Put(overlay,dialog);Grid.SetColumnSpan(overlay,2);Put((Grid)Content,overlay);
        modal=overlay;overlay.Focusable=true;overlay.Focus();
    }
    Grid modal;
    Action abort;
    void Dismiss(){if(abort!=null){var a=abort;abort=null;a();} if(modal!=null){((Grid)Content).Children.Remove(modal);modal=null;}}
    void CaptureMouse(Step a){
        var area=Box(Col(Ico("\uE962",34),Note("Pressione o botão do mouse que deseja utilizar dentro desta área.")),tint,24);
        MarginOf(area,18,0,14);
        area.PreviewMouseDown+=(s,e)=>{e.Handled=true;
            a.Mouse=(new[]{MouseButton.Left,MouseButton.Right,MouseButton.Middle,MouseButton.XButton1,MouseButton.XButton2}).ToList().IndexOf(e.ChangedButton);
            if(a.Mouse<0)a.Mouse=0;
            area.PreviewMouseUp+=(o,args)=>{args.Handled=true;Dismiss();Draw();};
        };
        Modal("Selecionar botão do mouse",Col(area,Btn("Cancelar",Dismiss)));
    }
    void Position(Step a){
        var prompt=LabelOf("Posicione o cursor em 3 segundos…");
        var timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};int left=3;
        timer.Tick+=delegate{
            if(--left==0){var p=System.Windows.Forms.Cursor.Position;a.X=p.X;a.Y=p.Y;a.Fixed=true;Dismiss();Draw();}
            else prompt.Text="Capturando em "+left+" s…";};
        abort=timer.Stop;Modal("Capturar posição",Col(prompt,Note("Mova o mouse sem clicar. Esc cancela."),Btn("Cancelar",Dismiss)));timer.Start();
    }
    void IntervalFields(StackPanel panel,Options o){
        Put(panel,LabelOf("Intervalo entre "+(page==1?"cliques":"pressionamentos")));
        var units=new[]{"Milissegundos","Segundos","Minutos"};
        Put(panel,Split(Num(o.Interval,1,86400000,n=>o.Interval=n),MenuButton(units[o.Unit],units,i=>o.Unit=i)));
        var quick=Put(panel,Seg(new[]{"10 ms","50 ms","100 ms","250 ms","500 ms","1 s","5 s"},-1,i=>{
            o.Unit=0;o.Interval=new[]{10,50,100,250,500,1000,5000}[i];
            if(page==2 && o.Action.Hold>=o.Interval)o.Action.Hold=o.Interval/2;
        }));MarginOf(quick,7);
    }
    void RepeatFields(StackPanel panel,Options o,bool macro=false){
        Put(panel,LabelOf("Repetições"));
        Put(panel,Seg(macro?new[]{"Sem limite","Por quantidade"}:new[]{"Sem limite","Por quantidade","Por duração"},o.Mode,i=>o.Mode=i));
        if(o.Mode==1){Put(panel,Note(macro?"Ciclos completos":page==1&&o.Double?"Pares de cliques":"Quantidade de ações"));Put(panel,Num(o.Count,1,1000000,n=>o.Count=n));}
        if(o.Mode==2){Put(panel,Note("Duração em segundos"));Put(panel,Num(o.Seconds,1,86400,n=>o.Seconds=n));}
    }
    bool advanced;
    void ClickFields(StackPanel p,Options o){
        var a=o.Action;var names=Step.Buttons.Concat(new[]{"Personalizado…"}).ToArray();
        Put(p,LabelOf("Botão do mouse"));
        Put(p,Split(MenuButton(names[a.Mouse],names,i=>{if(i<5)a.Mouse=i;else Dispatcher.BeginInvoke(new Action(()=>CaptureMouse(a)));}),Btn("Capturar botão",()=>CaptureMouse(a))));
        Put(p,LabelOf("Tipo de clique"));Put(p,Seg(new[]{"Clique simples","Clique duplo"},o.Double?1:0,i=>o.Double=i==1));
        IntervalFields(p,o);RepeatFields(p,o);
        var more=Put(p,Flat(advanced?"⌃   Posição do clique":"⌄   Posição do clique  ·  "+(a.Fixed?a.X+", "+a.Y:"Cursor atual"),()=>{advanced=!advanced;Draw();},"Opções avançadas"));
        MarginOf(more,7);more.HorizontalContentAlignment=HorizontalAlignment.Left;
        if(advanced){
            Put(p,Seg(new[]{"Cursor atual","Coordenadas X e Y"},a.Fixed?1:0,i=>a.Fixed=i==1));
            if(a.Fixed){Put(p,LabelOf("Coordenadas da tela"));
                Put(p,Split(Num(a.X,-100000,100000,x=>a.X=x),Num(a.Y,-100000,100000,y=>a.Y=y),Btn("Capturar",()=>Position(a))));}
        }
    }
 }
}
