using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using System.Windows.Input;
using System.Collections.Generic;
namespace Motio {
 partial class Shell {
    Engine engine=new Engine(new Output());
    int current,executions,best=1,total;
    long activeMs;
    DateTime started;
    bool recording,recPause;
    TextBlock counter;
    List<Step> sequence=new List<Step>();
    string macroName="Minha macro";
    partial void KeyboardFields(StackPanel p,Options o);
    partial void MacroPage(Grid host);
    partial void Other(Grid host);
    partial void EditShortcut(int index);
    partial void Prepare();
    partial void CheckKeys(Plan p);
    partial void StoreResult(string state);
    partial void RecordStop();
    partial void Notify(string message);
    partial void Init(){
        Prepare();
        if(preview)return;
        PreviewKeyDown+=(s,e)=>{if(e.Key==Key.Escape && modal!=null){Dismiss();e.Handled=true;}};
        var pulse=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(60)};
        pulse.Tick+=delegate{
            if(current!=0&&!engine.Busy)Finish();
            else if(current!=0||recording){if(Hotkeys.Emergency())Halt();else Refresh();}
        };
        pulse.Start();Closed+=delegate{pulse.Stop();engine.Stop();engine.Join();};
    }
    partial void View(int index,Grid host){
        validations.Clear();
        if(index==3){MacroPage(host);return;}
        if(index>=4){Other(host);return;}
        var o=index==1?cfg.Click:cfg.Keys;
        var body=GridOf("258 *");
        Put(body,Portrait(index));
        var fields=Col();var area=Put(body,Box(Scroll(fields),white,14),1);MarginOf(area,0,0,0,16);
        if(index==1)ClickFields(fields,o);else KeyboardFields(fields,o);
        fields.IsEnabled=current==0&&!recording;
        Section(host,titles[index],descriptions[index-1],body,ControlsFor(index));
    }
    Border Portrait(int index){
        var g=GridOf("*","* a a a");
        var b=Box(g,white,16,22,false);b.Background=Fade(cards[index-1],ends[index-1]);
        bool on=current==index||recording&&index==3;
        bool resting=on&&(engine.Paused||recPause);
        var image=Put(g,PortraitArt(resting?4:recording&&index==3?5:index,on&&!resting));Middle(image);
        counter=Put(g,Txt(on?"Em andamento":"Pronto para iniciar",17,true),0,1);Center(counter);
        var shortcut=Put(g,Btn("Atalho de execução    "+cfg.Shortcuts[index-1],()=>EditShortcut(index-1),false,"Alterar atalho"),0,2);
        MarginOf(shortcut,18,0,5);
        var note=Put(g,Note("F8 interrompe tudo"),0,3);Center(note);return b;
    }
    Grid ControlsFor(int index){
        var footer=GridOf("* a a");
        Put(footer,Txt(current==0?"Pelo botão, você tem 3 s para mudar de janela.":"F8 para imediatamente.",13,false,sub));
        var stop=Put(footer,Btn("■   Parar",Halt),1);stop.IsEnabled=current!=0||recording;MarginOf(stop,0,10);
        var go=Put(footer,Btn(current!=0?engine.Paused?"▶   Retomar":"Ⅱ   Pausar":index==1?"▶   Iniciar cliques":index==2?"▶   Iniciar teclas":"▶   Reproduzir",()=>Toggle(index,3000),true),2);
        go.MinWidth=167;go.Height=46;go.IsEnabled=!recording && (current==0||current==index);return footer;
    }
    partial void Begin(int index){
        if(current!=0||recording){Halt();return;}
        var p=Col(Note("O MOTIO começa em 3 segundos. F8 interrompe a execução."));
        for(int i=1;i<=3;i++){
            int k=i;var b=Put(p,Btn(titles[k]+"    ·    "+cfg.Shortcuts[k-1],()=>{Dismiss();Open(k);Toggle(k,3000);},k==1));MarginOf(b,9);
        }
        Put(p,Flat("Cancelar",Dismiss,"Fechar"));Modal("Iniciar automação",p);
    }
    void Toggle(int index,int prep){
        if(recording||modal!=null)return;
        if(current!=0){
            if(current==index&&engine.Busy){
                bool pause=!engine.Paused;
                engine.Pause(pause);
                if(pause)StoreResult("Pausada");
                Draw();
            }
            return;
        }
        if(!Valid())return;
        try{
            var p=Plan.Make(index,index==3?macroName:titles[index],index==1?cfg.Click:index==2?cfg.Keys:cfg.Play,sequence);
            CheckKeys(p);Persist();engine.Start(p,prep);current=index;started=DateTime.Now;executions++;Draw();
            Notify(prep>0?"Início em 3 segundos. F8 para.":p.Name+" iniciada. F8 para.");
        }catch(Exception ex){Info(ex.Message);}
    }
    void Halt(){if(recording)RecordStop();else if(current!=0){engine.Stop();engine.Join();if(!engine.Busy)Finish();}}
    void Finish(){
        if(current==0)return;
        StoreResult(engine.Result);activeMs+=engine.Elapsed;
        if(current==1){total+=engine.Clicks;best=Math.Max(best,Engine.Combo(engine.Clicks));}
        current=0;Persist();Notify(engine.Result);Draw();
        if(engine.Result!="Concluída"&&engine.Result!="Interrompida")Info(engine.Result);
    }
    static string TimeText(long ms){var t=TimeSpan.FromMilliseconds(ms);return ((int)t.TotalHours).ToString("00")+":"+t.Minutes.ToString("00")+":"+t.Seconds.ToString("00");}
    partial void OnDraw(){Refresh();}
    void Refresh(){
        int now=current==1?engine.Clicks:0;
        if(hotkeys!=null&&!hotkeys.Safe)status.Text="F8 indisponível";
        if(current!=0||recording){
            status.Text=(recording?recPause?"●   Gravação pausada":"●   Gravando":(engine.Paused?"Ⅱ   Pausa":"●   "+titles[current]))+"    ·    F8 para";
            status.Foreground=B(recording?"#F44C79":accent);
            if(counter!=null && (page==current||page==3&&recording))counter.Text=recording?sequence.Count+" ações":engine.Hits+" ações   ·   "+TimeText(engine.Elapsed);
        }
        if(page!=0)return;
        int mult=Engine.Combo(now),goal=now<10?10:now<25?25:now<50?50:100;
        if(combo.Text!="×"+mult && cfg.Motion!=0){
            var pop=new ScaleTransform(1,1);combo.RenderTransformOrigin=new Point(.35,.5);combo.RenderTransform=pop;
            var effect=new System.Windows.Media.Animation.DoubleAnimation(1.28,1,TimeSpan.FromMilliseconds(310));
            pop.BeginAnimation(ScaleTransform.ScaleXProperty,effect);pop.BeginAnimation(ScaleTransform.ScaleYProperty,effect);
        }
        combo.Text="×"+mult; clicks.Text=cfg.Stats?(total+now).ToString("N0"):"—";
        nclick.Text=cfg.Stats?clicks.Text+" cliques nesta sessão":"Estatísticas desativadas";
        progress.Text=Math.Min(now,goal)+" / "+goal;
        var track=(Border)bar.Parent; bar.Width=Math.Max(0,track.ActualWidth*Math.Min(1,now/(double)goal));
        record.Text=cfg.Stats?"×"+Math.Max(best,mult):"—";runs.Text=cfg.Stats?executions.ToString():"—";
        elapsed.Text=cfg.Stats?TimeText(activeMs+(current>0?engine.Elapsed:0)):"—";
    }
 }
}
