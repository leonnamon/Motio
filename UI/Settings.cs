using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Diagnostics;
using System.Linq;
using System.Collections.Generic;
using Microsoft.Win32;
using Forms=System.Windows.Forms;

namespace Motio {
 partial class Shell {
    Forms.NotifyIcon tray;
    readonly List<string> alerts=new List<string>();
    bool saveBlocked;
    int filter,period;
    partial void Persist(){
        if(preview||saveBlocked)return;
        try{Store.Save(cfg,Store.PathName);}
        catch(Exception e){Info("Não foi possível salvar as preferências. "+e.Message);}
    }
    partial void StoreResult(string state){
        var entry=new Entry{Name=engine.Job.Name,State=state,When=started,Type=current,Duration=engine.Elapsed,Count=engine.Hits,Clicks=engine.Clicks};
        cfg.History.Insert(0,entry);
        if(cfg.History.Count>500)cfg.History.RemoveAt(500);
        Persist();
    }
    void Restore(){
        Show();WindowState=WindowState.Normal;Activate();
    }
    void Tray(){
        if(preview||tray==null)return;
        tray.Visible=cfg.Tray;
        if(!cfg.Tray&&!IsVisible)Restore();
    }
    void Welcome(){
        var p=Col(Mia(5,120),LabelOf("Auto Click   ·   "+cfg.Shortcuts[0]),Note("Repita cliques no cursor ou em coordenadas fixas."),
                LabelOf("Auto Keyboard   ·   "+cfg.Shortcuts[1]),Note("Repita uma tecla ou combinação na janela ativa."),
                LabelOf("Macro Studio   ·   "+cfg.Shortcuts[2]),Note("Grave, edite e reproduza uma sequência. F8 para tudo."));
        var b=Put(p,Btn("Vamos começar",()=>{Dismiss();cfg.Welcome=false;Persist();},true));MarginOf(b,14);
        Modal("Oi! Sou a Mia, do MOTIO.",p);
    }
    partial void Prepare(){
        if(preview)return;
        #if DIAGNOSTIC
        saveBlocked=true;
        #else
        try{cfg=Store.Load(Store.PathName);}
        catch{saveBlocked=true;MessageBox.Show("Perfil local inválido. O MOTIO abriu com os padrões e não substituirá o arquivo. Revise "+Store.PathName,"MOTIO");}
        if(cfg.Macros.Count>0)LoadMacro(cfg.Macros[0]);
        #endif
        ContentRendered+=delegate{
            if(tray!=null)return;
            Register();
            tray=new Forms.NotifyIcon{Text="MOTIO",Icon=System.Drawing.Icon.ExtractAssociatedIcon(Process.GetCurrentProcess().MainModule.FileName)};
            tray.DoubleClick+=delegate{Restore();};
            var menu=new Forms.ContextMenuStrip();
            menu.Items.Add("Abrir MOTIO",null,(s,e)=>Restore());
            menu.Items.Add("Parar tudo",null,(s,e)=>Halt());
            menu.Items.Add("Sair",null,(s,e)=>{Restore();Close();});tray.ContextMenuStrip=menu;Tray();
            if(!hotkeys.Safe)status.Text="F8 indisponível";
            if(cfg.Welcome)Welcome();else if(cfg.Minimized)WindowState=WindowState.Minimized;
            #if DIAGNOSTIC
            Console.WriteLine("Loaded");
            Dispatcher.BeginInvoke(new Action(()=>{Console.WriteLine("OK abertura");Close();}));
            #endif
        };
        StateChanged+=delegate{if(WindowState==WindowState.Minimized&&cfg.Tray&&tray!=null)Hide();};
        Closing+=(s,e)=>{
            if((recording||current!=0)&&cfg.Confirm){
                if(recording&&!recPause)RecordPause();
                if(current!=0)engine.Pause(true);
                if(!Confirm("Parar a automação e fechar o MOTIO?")){e.Cancel=true;Draw();return;}
            }
            Halt();
            if(!CanReplace()){e.Cancel=true;return;}
            Persist();
        };
        Closed+=delegate{if(hotkeys!=null)hotkeys.Dispose();if(tray!=null){tray.Visible=false;tray.Dispose();}};
        SystemEvents.UserPreferenceChanged+=OnPreference;
        Closed+=delegate{SystemEvents.UserPreferenceChanged-=OnPreference;};
    }
    void OnPreference(object sender,UserPreferenceChangedEventArgs args){
        Dispatcher.BeginInvoke(new Action(()=>{if(cfg.Theme==2&&dark!=Platform.Dark&&modal==null)Draw();}));
    }
    partial void Notify(string message){
        alerts.Insert(0,DateTime.Now.ToString("HH:mm")+"   "+message);
        if(alerts.Count>12)alerts.RemoveAt(12);
        if(cfg.Notify&&tray!=null&&tray.Visible)tray.ShowBalloonTip(1800,"MOTIO",message,Forms.ToolTipIcon.Info);
    }
    partial void Notices(){
        var p=Col();
        if(alerts.Count==0)Put(p,Note("Nenhuma notificação nesta sessão."));
        foreach(string s in alerts.Take(7))Put(p,Note(s));
        Put(p,Split(Btn("Fechar",Dismiss),Btn("Ver histórico",()=>{Dismiss();Open(4);},true)));
        Modal("Notificações",p);
    }
    const string runPath=@"Software\Microsoft\Windows\CurrentVersion\Run";
    bool Starts(){
        if(preview)return false;
        using(var key=Registry.CurrentUser.OpenSubKey(runPath))return key!=null&&key.GetValue("MOTIO")!=null;
    }
    void Startup(bool enable){
        try{
            using(var key=Registry.CurrentUser.CreateSubKey(runPath)){
                if(enable)key.SetValue("MOTIO","\""+Process.GetCurrentProcess().MainModule.FileName+"\"");
                else key.DeleteValue("MOTIO",false);
            }
        }catch(Exception ex){Info(ex.Message);Draw();}
    }
    void Switch(StackPanel p,string caption,bool on,Action<bool> action){
        var row=Put(p,GridOf("* a"));MarginOf(row,6);
        Put(row,Txt(caption,14));
        var b=Put(row,Btn(on?"Ativo":"Inativo",()=>{action(!on);Persist();Draw();},on),1);
        b.MinHeight=31;b.MinWidth=80;b.Padding=new Thickness(9,4,9,4);
    }
    void Settings(Grid host){
        var p=Col();
        Put(p,LabelOf("Aparência"));
        Put(p,Seg(new[]{"Claro","Escuro","Sistema"},cfg.Theme,i=>{cfg.Theme=i;Persist();}));
        Put(p,LabelOf("Animações da Mia"));
        Put(p,Seg(new[]{"Desligadas","Suaves","Normais"},cfg.Motion,i=>{cfg.Motion=i;Persist();}));
        Put(p,LabelOf("Atalhos globais"));
        for(int i=0;i<3;i++){
            int index=i;var line=Put(p,GridOf("* 175"));MarginOf(line,6);
            Put(line,Txt(titles[i+1]));Put(line,Btn(cfg.Shortcuts[i],()=>EditShortcut(index),false,"Clique para alterar"),1);
        }
        Put(p,Note("F8 é reservado para parar tudo. F12 é reservado pelo Windows."));
        Put(p,LabelOf("Inicialização"));
        Switch(p,"Abrir ao entrar no Windows",Starts(),Startup);
        Switch(p,"Começar minimizado",cfg.Minimized,b=>cfg.Minimized=b);
        Switch(p,"Minimizar para a bandeja",cfg.Tray,b=>{cfg.Tray=b;Tray();});
        Put(p,LabelOf("Comportamento"));
        Switch(p,"Confirmar ao fechar durante a execução",cfg.Confirm,b=>cfg.Confirm=b);
        Switch(p,"Notificações na bandeja",cfg.Notify,b=>cfg.Notify=b);
        Switch(p,"Mostrar estatísticas da sessão",cfg.Stats,b=>cfg.Stats=b);
        var welcome=Put(p,Btn("Rever introdução",Welcome));MarginOf(welcome,16);
        var grid=GridOf("* 225");
        Put(grid,Box(Scroll(p),white,18));
        var helper=Put(grid,Col(Mia(5,151),LabelOf("Tudo no seu PC"),Note("As preferências, o histórico e as macros salvas ficam na pasta local do MOTIO."),Note("O aplicativo sempre abre com as automações desligadas.")),1);
        MarginOf(helper,28,0,0,20);
        Section(host,"Configurações","Personalize o MOTIO para a sua rotina.",grid);
    }
    void History(Grid host){
        var frame=GridOf("*","a *");
        string[] types={"Todos os tipos","Auto Click","Auto Keyboard","Macro"},when={"Todo o período","Hoje","Últimos 7 dias","Últimos 30 dias"};
        Put(frame,Split(MenuButton(types[filter],types,i=>filter=i),MenuButton(when[period],when,i=>period=i),
            Btn("Limpar histórico",()=>{if(Confirm("Apagar todo o histórico local?")){cfg.History.Clear();Persist();Draw();}})));
        var list=Col();var sc=Put(frame,Scroll(list),0,1);MarginOf(sc,14);
        DateTime since=period==0?DateTime.MinValue:DateTime.Today.AddDays(period==1?0:period==2?-6:-29);
        foreach(var entry in cfg.History.Where(a=>(filter==0||a.Type==filter)&&a.When>=since)){
            var row=GridOf("* 145 130 155");var cell=Put(list,Box(row,white,13,15));MarginOf(cell,0,0,8);
            Put(row,Col(Txt(entry.Name,15,true),Note(titles[entry.Type]+"  ·  "+entry.When.ToString("dd/MM/yyyy HH:mm"))));
            Put(row,Txt(TimeText(entry.Duration),14,false,sub),1);
            Put(row,Txt(entry.Count+(entry.Count==1?(entry.Type==1?" clique":entry.Type==2?" tecla":" ação"):(entry.Type==1?" cliques":entry.Type==2?" teclas":" ações")),14),2);
            Put(row,Txt(entry.State,14,true,accent),3);
        }
        if(list.Children.Count==0){
            var empty=Put(list,Col(Mia(4,142),Txt("Nenhuma atividade por aqui",18,true),Note("As execuções aparecem depois de uma pausa ou parada.")));
            Center(empty);MarginOf(empty,60);
        }
        Section(host,"Histórico","Até 500 registros neste computador.",frame);
    }
    partial void Other(Grid host){if(page==4)History(host);else Settings(host);}
 }
}
