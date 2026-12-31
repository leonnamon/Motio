using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Threading;
using System.Collections.Generic;

namespace Motio {
 partial class Shell {
    int tab;
    Macro selected;
    Recorder recorder;
    Window banner;
    TextBlock bannerText;
    DispatcherTimer recTimer;
    bool dirty;
    int remaining;
    bool CanReplace(){return !dirty||Confirm("Substituir as alterações ainda não salvas?");}
    void LoadMacro(Macro m){
        selected=m;sequence=m==null?new List<Step>():m.Steps.Select(s=>s.Copy()).ToList();
        macroName=m==null?"Minha macro":m.Name;dirty=false;
    }
    void SaveMacro(bool copy){
        var name=macroName.Trim();
        if(name.Length==0||name.Length>60||sequence.Count==0){Info("Use um nome de até 60 caracteres e inclua pelo menos uma ação.");return;}
        if(copy)name+=" · cópia";
        string stem=name;int id=2;
        while(cfg.Macros.Any(m=>(copy||m!=selected)&&string.Equals(name,m.Name,StringComparison.OrdinalIgnoreCase)))
            name=stem+" "+id++;
        var saved=copy||selected==null?new Macro():selected;
        if(!cfg.Macros.Contains(saved))cfg.Macros.Add(saved);
        saved.Name=name;saved.Steps=sequence.Select(s=>s.Copy()).ToList();
        LoadMacro(saved);Persist();Draw();Notify("Macro salva localmente.");
    }
    void RecordStart(){
        if(current!=0||hotkeys==null||!hotkeys.Safe){Info("A gravação requer F8 disponível e nenhuma execução ativa.");return;}
        if(recording&&sequence.Count>=5000){Info("Limite de 5.000 ações. Finalize a gravação.");return;}
        if(!recording){
            if(sequence.Count>0&&!Confirm("Começar uma nova sequência? A lista atual será substituída. As macros salvas serão mantidas."))return;
            LoadMacro(null);recording=true;
        }
        recPause=false;remaining=3;
        bannerText=Txt("●   Selecione a janela em 3 s   ·   F8 finaliza",14,true,"White");
        banner=new Window{WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,ShowInTaskbar=false,
            Topmost=true,ShowActivated=false,Width=366,Height=42,Left=SystemParameters.WorkArea.Left+(SystemParameters.WorkArea.Width-366)/2,
            Top=SystemParameters.WorkArea.Top+4,Content=Box(bannerText,"#B22957",10,0,false),IsHitTestVisible=false};
        banner.Show();
        recTimer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};
        recTimer.Tick+=delegate{
            if(!recording||recPause)return;
            if(remaining>0){
                remaining--;
                if(remaining>0){bannerText.Text="●   Escolha a janela em "+remaining+" s   ·   F8 finaliza";return;}
                try{
                    recorder=new Recorder(new WindowInteropHelper(this).Handle,sequence,cfg.Shortcuts);
                    recTimer.Interval=TimeSpan.FromMilliseconds(100);
                }catch(Exception err){RecordPause();Info(err.Message);return;}
            }
            if(!recorder.Active ||sequence.Count>=5000){RecordPause();return;}
            bannerText.Text="●   Gravando    ·    "+sequence.Count+" ações    ·    F8 finaliza";
        };
        recTimer.Start();Draw();
    }
    void EndCapture(){
        if(recTimer!=null){recTimer.Stop();recTimer=null;}
        if(recorder!=null){recorder.Dispose();recorder=null;}
        if(banner!=null){banner.Close();banner=null;}
        dirty=sequence.Count>0;
    }
    void RecordPause(){EndCapture();recPause=true;Draw();}
    partial void RecordStop(){EndCapture();recording=recPause=false;tab=1;Open(3);}
    void Alter(Action action){action();dirty=true;Draw();}
    void Editor(Step step){
        bool isMouse=step.Mouse>=0;
        var p=Col();var key=Field(step.Key==""?"R":step.Key,s=>{});
        int button=Math.Max(0,step.Mouse);
        var choose=Btn(Step.Buttons[button]+"    ⌄",()=>{});
        var menu=new ContextMenu();
        for(int n=0;n<5;n++){
            int i=n;var item=new MenuItem{Header=Step.Buttons[i]};item.Click+=delegate{button=i;choose.Content=Step.Buttons[i];};menu.Items.Add(item);
        }
        choose.Click+=delegate{menu.PlacementTarget=choose;menu.IsOpen=true;};
        var x=Field(step.X.ToString(),s=>{});var y=Field(step.Y.ToString(),s=>{});
        var location=new CheckBox{Content="Usar posição fixa (X e Y)",Foreground=B(ink),IsChecked=step.Fixed};
        MarginOf(location,10,0,7);
        var mousePanel=Col(LabelOf("Botão"),choose,location,Split(x,y));
        var hold=Field(step.Hold.ToString(),s=>{});
        var keyPanel=Col(LabelOf("Tecla ou combinação"),key,LabelOf("Manter pressionada (ms)"),hold);
        var delay=Field(step.Delay.ToString(),s=>{});
        Action update=()=>{mousePanel.Visibility=isMouse?Visibility.Visible:Visibility.Collapsed;keyPanel.Visibility=isMouse?Visibility.Collapsed:Visibility.Visible;};
        Put(p,LabelOf("Tipo de ação"));
        Put(p,Split(Btn("Mouse",()=>{isMouse=true;update();}),Btn("Teclado",()=>{isMouse=false;update();})));
        Put(p,mousePanel);Put(p,keyPanel);update();
        Put(p,LabelOf("Intervalo até a próxima ação (ms)"));Put(p,delay);
        var save=Btn("Aplicar",()=>{
            try{
                var value=new Step{Mouse=isMouse?button:-1,Key=isMouse?"":key.Text,Delay=int.Parse(delay.Text),Hold=isMouse?0:int.Parse(hold.Text),
                    Fixed=isMouse&&location.IsChecked==true,X=int.Parse(x.Text),Y=int.Parse(y.Text)};
                if(!isMouse)Chord.Validate(value.Key,cfg.Shortcuts);
                if(value.Hold<0||value.Hold>60000||value.Delay<10||value.Delay>86400000)throw new ArgumentException("Use intervalo de 10 ms a 24 h e duração de 0 a 60.000 ms.");
                int pos=sequence.IndexOf(step);if(pos<0)sequence.Add(value);else sequence[pos]=value;
                dirty=true;Dismiss();Draw();
            }catch(Exception ex){Info(ex.Message);}
        },true);
        var controls=Put(p,Split(Btn("Cancelar",Dismiss),save));MarginOf(controls,17);
        Modal("Editar ação",p);
    }
    void Timeline(StackPanel p){
        var tools=Put(p,Split(Btn("+ Adicionar",()=>Editor(new Step{Key="R"})),Btn("Duplicar macro",()=>SaveMacro(true)),
            Btn("Excluir macro",()=>{if(selected!=null&&Confirm("Excluir a macro salva “"+selected.Name+"”?")){cfg.Macros.Remove(selected);LoadMacro(null);Persist();Draw();}})));
        MarginOf(tools,10);
        if(sequence.Count==0){Put(p,Note("Adicione uma ação ou grave uma sequência para editar."));return;}
        var list=new ListBox{Height=219,Background=B(baseBg),Foreground=B(ink),BorderBrush=B(edge),FontSize=14};
        ScrollViewer.SetHorizontalScrollBarVisibility(list,ScrollBarVisibility.Disabled);
        list.ItemsSource=sequence.Select((a,i)=>(i+1).ToString("00")+"   "+(a.Mouse<0?"Tecla":"Clique")+"    "+a+"     ·    "+a.Delay+" ms").ToList();
        list.SelectedIndex=Math.Max(0,Math.Min(focusRow,sequence.Count-1));list.ScrollIntoView(list.SelectedItem);
        list.SelectionChanged+=delegate{if(list.SelectedIndex<0)list.SelectedIndex=0;focusRow=list.SelectedIndex;};
        list.MouseDoubleClick+=delegate{if(list.SelectedIndex>=0)Editor(sequence[list.SelectedIndex]);};
        Put(p,LabelOf("Ações e intervalo até a próxima"));Put(p,list);
        Action<int> move=d=>{int j=list.SelectedIndex,k=j+d;if(j<0||k<0||k>=sequence.Count)return;
            Alter(()=>{var a=sequence[j];sequence.RemoveAt(j);sequence.Insert(k,a);focusRow=k;});};
        var row=Put(p,Split(Btn("↑",()=>move(-1),false,"Subir"),Btn("↓",()=>move(1),false,"Descer"),
            Btn("Editar",()=>Editor(sequence[list.SelectedIndex])),
            Btn("Copiar",()=>Alter(()=>sequence.Insert(list.SelectedIndex+1,sequence[list.SelectedIndex].Copy()))),
            Btn("Remover",()=>Alter(()=>sequence.RemoveAt(list.SelectedIndex)))));
        MarginOf(row,8);
        foreach(Button b in row.Children){b.Padding=new Thickness(1,5,1,5);b.FontSize=12;}
    }
    int focusRow;
    partial void MacroPage(Grid host){
        var grid=GridOf("250 *");Put(grid,Portrait(3));
        var p=Col();var frame=Put(grid,Box(Scroll(p),white,16),1);MarginOf(frame,0,0,0,15);
        var tabs=Put(p,Seg(new[]{"Gravar","Editar","Reproduzir"},tab,i=>tab=i));tabs.IsEnabled=!recording&&current==0;
        if(tab==0){
            Put(p,LabelOf("Gravação em uma janela"));
            Put(p,Note("Depois de clicar em Gravar, passe para o aplicativo desejado em 3 segundos. Ao trocar de janela a gravação pausa."));
            Put(p,Note("Registra teclas, combinações, cliques e intervalos. Evite senhas e dados pessoais. F8 finaliza a gravação."));
            var r=Put(p,Split(Btn(!recording?"●   Gravar":recPause?"▶   Continuar":"Ⅱ   Pausar",()=>{if(recording&&!recPause)RecordPause();else RecordStart();},true),
                Btn("Finalizar",()=>{if(recording)RecordStop();})));MarginOf(r,16);r.IsEnabled=current==0;
            r.Children[1].IsEnabled=recording;
        }else{
            Put(p,LabelOf("Minhas macros"));
            Put(p,Split(MenuButton(selected==null?"Nova macro":selected.Name,new[]{"Nova macro"}.Concat(cfg.Macros.Select(m=>m.Name)),i=>{if(CanReplace())LoadMacro(i==0?null:cfg.Macros[i-1]);}),
                Field(macroName,s=>{macroName=s;dirty=true;}),Btn("Salvar",()=>SaveMacro(false),true)));
            if(tab==1)Timeline(p);else{
                Put(p,Note(sequence.Count+" ações na sequência. Confira as posições antes de executar."));
                RepeatFields(p,cfg.Play,true);Put(p,LabelOf("Intervalo extra entre ciclos (ms)"));Put(p,Num(cfg.Play.Interval,0,86400000,n=>cfg.Play.Interval=n));
            }
            p.IsEnabled=current==0;
        }
        Section(host,"Macro Studio","Grave, edite e reproduza sequências de ações.",grid,tab==2||current!=0?ControlsFor(3):null);
    }
 }
}
