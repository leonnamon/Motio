using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Shell;
using System.Windows.Threading;
using System.Linq;

namespace Motio {
 static class Program {
    [STAThread] static void Main(){
        bool first;
        using(var mutex=new System.Threading.Mutex(true,@"Local\Motio.Desktop.01",out first)){
            if(!first){MessageBox.Show("O MOTIO já está aberto. Verifique a bandeja do Windows.","MOTIO");return;}
            try{
                var app=new Application();
                app.Run(new Shell(false));
            }catch(Exception ex){
                var detail=ex.GetBaseException().Message;
                #if DIAGNOSTIC
                Console.Error.WriteLine(ex);Environment.ExitCode=1;
                #else
                MessageBox.Show("Não foi possível abrir o MOTIO. "+detail,"MOTIO");
                #endif
            }
        }
    }
 }
 partial class Shell : Window {
    internal bool preview;
    internal int page;
    string[] titles={"Início","Auto Click","Auto Keyboard","Macro","Histórico","Configurações"};
    string[] icons={"\uE80F","\uE962","\uE765","\uE7FC","\uE81C","\uE713"};
    string[] descriptions={"Faça cliques automáticos com precisão.","Repita teclas e combinações automaticamente.","Grave e reproduza sequências de ações."};
    TextBlock status,clicks,elapsed,record,runs,combo,progress,nclick;
    Border bar;
    public Shell(bool render){
        preview=render; Title="MOTIO"; FontFamily=new FontFamily("Segoe UI"); FontSize=14;
        Width=1140;Height=696;MinWidth=948;MinHeight=655;
        WindowStartupLocation=WindowStartupLocation.CenterScreen;
        if(!preview){Width=Math.Min(Width,SystemParameters.WorkArea.Width); Height=Math.Min(Height,SystemParameters.WorkArea.Height);}
        WindowChrome.SetWindowChrome(this,new WindowChrome{CaptionHeight=0,ResizeBorderThickness=new Thickness(6),GlassFrameThickness=new Thickness(0),CornerRadius=new CornerRadius(0),UseAeroCaptionButtons=false});
        UseLayoutRounding=true;
        Init(); Draw();
    }
    partial void Init();
    partial void OnDraw();
    partial void View(int index,Grid host);
    partial void Begin(int index);
    
    partial void Notices();
    partial void Persist();
    internal void Open(int i){page=i;Draw();}
    internal void Theme(int t){cfg.Theme=t;Draw();Persist();}
    void Draw(){
        Palette();validations.Clear();counter=null;
        var layout=GridOf("200 *");layout.Background=B(baseBg);Content=layout;
        var nav=GridOf("*","76 * 86");
        var sidebar=Put(layout,Box(nav,white,0,0,false));sidebar.BorderBrush=B(edge);sidebar.BorderThickness=new Thickness(0,0,1,0);
        var word=Txt("MOTIO",23,true); word.FontFamily=new FontFamily("Segoe UI Black");
        var logo=new System.Windows.Shapes.Path{Data=Geometry.Parse("M1,27 L13,4 Q16,-1 20,5 L25,15 L31,4 Q34,-1 37,4 L49,27 Q51,33 45,33 L42,33 Q39,33 37,30 L33,20 L29,29 Q25,36 21,29 L16,20 L11,30 Q10,33 6,33 L4,33 Q-1,33 1,27 Z"),Fill=Fade("#384FEA","#846BFA"),Width=44,Height=29,Stretch=Stretch.Fill};
        MarginOf(logo,0,10);var brand=Put(nav,Row(logo,word));Center(brand);
        var buttons=Put(nav,Col(),0,1);MarginOf(buttons,16,13,0,13);
        for(int i=0;i<6;i++){
            int ix=i;
            if(i==5){var hr=Put(buttons,Box(null,edge,0,0,false));hr.Height=1;MarginOf(hr,13,4,15,4);}
            var icon=Ico(icons[i],20,i==page?accent:sub);MarginOf(icon,0,14,0,4);
            var b=Put(buttons,Flat(Row(icon,Txt(titles[i],15,i==page,i==page?accent:ink)),()=>Open(ix),titles[i],i==page));
            b.HorizontalContentAlignment=HorizontalAlignment.Left;b.Height=49;MarginOf(b,0,0,6);
        }
        var dot=Box(null,"White",0,10,false);dot.Width=dot.Height=16;dot.HorizontalAlignment=dark?HorizontalAlignment.Right:HorizontalAlignment.Left;
        var toggle=Box(dot,dark?accent2:"#B6C3E6",3,12,false);toggle.Width=39;toggle.Height=22;MarginOf(toggle,0,0,0,9);
        var themetxt=Txt(dark?"Claro":"Escuro",14,true);MarginOf(themetxt,0,0,0,10);
        var theme=Put(nav,Flat(Row(Ico(dark?"\uE706":"\uE708"),themetxt,toggle),()=>Theme(dark?0:1),"Trocar tema"),0,2);Center(theme);
        var right=Put(layout,GridOf("*","48 *"),1);
        var title=Put(right,GridOf("* a a a a a a")); title.Background=Brushes.Transparent;
        title.MouseLeftButtonDown+=(s,e)=>{if(e.ClickCount==2)Zoom();else DragMove();};
        status=Put(title,Txt("●   Pronto para usar",13,true,dark?"#73E5C8":"#157D66"),1);MarginOf(status,0,19);
        Put(title,Flat(Ico("\uEA8F",17,sub),()=>Notices(),"Notificações"),2);
        Put(title,Flat(Ico(icons[5],17,sub),()=>Open(5),"Configurações"),3);
        Put(title,Flat(Ico("\uE921",14,sub),()=>WindowState=WindowState.Minimized,"Minimizar"),4);
        Put(title,Flat(Ico("\uE922",13,sub),Zoom,"Maximizar ou restaurar"),5);
        var close=Put(title,Flat(Ico("\uE8BB",15,sub),Close,"Fechar"),6);MarginOf(close,0,10);
        var host=Put(right,GridOf(),0,1);MarginOf(host,0,24,23,24);
        if(page==0)Home(host);else View(page,host);
        OnDraw();
    }
    void Zoom(){WindowState=WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized;}
    void Home(Grid host){
        var content=Put(host,GridOf("*","* a a"));var hero=Put(content,GridOf("* * *"));
        var greeting=Txt("Olá!",45,true);greeting.FontFamily=new FontFamily("Segoe UI Black");
        var deco=Txt(" ✦",28,true,dark?"#AA97FF":"#648AFF");
        var intro=Put(hero,Col(Row(greeting,deco),Txt("O que vamos automatizar hoje?",17,false,sub)));Middle(intro);MarginOf(intro,0,0,14,6);
        var pic=Put(hero,Mia(dark?4:0,172),1);pic.VerticalAlignment=VerticalAlignment.Bottom; MarginOf(pic,0,0,-4);
        var cg=GridOf("a *","a a a a");var gam=Put(hero,Box(cg,tint,18,21,false),2);Middle(gam);MarginOf(gam,0,0,7,6);
        gam.Background=Fade(dark?"#332F60":"#DCDEFF",dark?"#222C51":"#E6EEFF");
        var flame=Txt("🔥",33,true,"#FF8B38");var flicker=new RotateTransform();flame.RenderTransformOrigin=new Point(.5,.9);flame.RenderTransform=flicker;if(current==1&&!engine.Paused)Loop(flicker,RotateTransform.AngleProperty,-7,7,.25);flame.FontFamily=new FontFamily("Segoe UI Emoji");MarginOf(flame,0,10);Put(cg,flame);Grid.SetRowSpan(flame,2);
        Put(cg,Txt("Seu combo atual",14,true),1);combo=Put(cg,Txt("×1",30,true),1,1);
        nclick=Put(cg,Txt("0 cliques nesta sessão",12,false,sub),1,2);
        var line=Put(cg,GridOf("* a"),0,3);Grid.SetColumnSpan(line,2); MarginOf(line,12);
        bar=Box(null,accent2,0,6,false);bar.HorizontalAlignment=HorizontalAlignment.Left;bar.Width=0;
        var track=Put(line,Box(bar,dark?"#414971":"#C6D1F8",0,6,false));track.Height=10;
        progress=Put(line,Txt("0 / 10",13,true),1);MarginOf(progress,0,0,0,13);
        var actions=Put(content,GridOf("* * * 0"),0,1);
        var latest=Col();var more=Put(actions,Box(latest,white,13,19),3);MarginOf(more,0,0,0,14);
        more.ClipToBounds=true;
        Put(latest,Txt("Últimas atividades",15,true));
        foreach(var e in cfg.History.Take(3)){
            var icon=Ico(icons[e.Type],18);MarginOf(icon,0,8);
            var activity=Put(latest,Row(icon,Col(Txt(titles[e.Type],13,true),Txt(e.Count+" ações  ·  "+e.When.ToString("HH:mm"),11,false,sub))));
            MarginOf(activity,18,0,4);
        }
        if(cfg.History.Count==0)Put(latest,Note("As automações recentes aparecerão aqui."));
        var viewAll=Put(latest,Flat("Ver histórico    →",()=>Open(4),"Abrir histórico"));MarginOf(viewAll,12);
        Action rail=()=>{bool show=actions.ActualWidth>=970;
            actions.ColumnDefinitions[3].Width=new GridLength(show?205:0);
            more.Visibility=show?Visibility.Visible:Visibility.Collapsed;};
        actions.SizeChanged+=delegate{rail();};rail();
        for(int j=0;j<3;j++){
            int index=j+1;
            var body=GridOf("*","* a 56 a");
            var card=Put(actions,Box(body,white,0,22,false),j);card.Height=307; card.Padding=new Thickness(18,10,18,16);
            card.Background=Fade(cards[j],ends[j]);MarginOf(card,0,j==2?0:7,0,j==0?0:7);
            var img=Put(body,Mia(index,145));img.VerticalAlignment=VerticalAlignment.Bottom;
            Put(body,Txt(titles[index],22,true),0,1);
            var desc=Put(body,Txt(descriptions[j],14.5,false,dark?"#D7E1FF":"#293F75"),0,2);desc.VerticalAlignment=VerticalAlignment.Top; MarginOf(desc,4);
            var configure=Put(body,Btn("Configurar    →",()=>Open(index)),0,3);
            configure.Background=B(dark?"#30FFFFFF":"#CCFFFFFF");configure.BorderThickness=new Thickness(0);configure.FontSize=15;
        }
        var stats=GridOf("* * * * a");
        var footer=Put(content,Box(stats,white,13,20),0,2);MarginOf(footer,16);
        clicks=Metric(stats,0,icons[1],"0","cliques");elapsed=Metric(stats,1,"\uE823","00:00:00","tempo ativo");
        record=Metric(stats,2,"\uE734","×1","maior combo");runs=Metric(stats,3,"\uE768","0","execuções");
        var start=Put(stats,Btn(current!=0||recording?"■   Parar":"▶   Iniciar",()=>Begin(0),true,current!=0||recording?"Parar execução":"Escolher uma automação"),4);start.MinWidth=116;start.Height=44;Middle(start);
    }
    TextBlock Metric(Grid g,int i,string code,string value,string desc){
        var val=Txt(value,17,true);var icon=Ico(code,19,i==2?"#EEA12C":accent);MarginOf(icon,0,10);
        var item=Put(g,Row(icon,Col(val,Txt(desc,12,false,sub))),i);Center(item);return val;
    }
 }
}
