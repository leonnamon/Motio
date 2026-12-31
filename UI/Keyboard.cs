using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
namespace Motio {
 partial class Shell {
    Hotkeys hotkeys;
    static string[] keys=Enumerable.Range(65,26).Concat(Enumerable.Range(48,10)).Concat(Enumerable.Range(112,12))
        .Concat(new[]{37,38,39,40,13,32,9,8,46,27,16,17,18,36,35,33,34,45}).Select(Chord.Label).ToArray();
    void Register(){
        hotkeys=new Hotkeys(new WindowInteropHelper(this).Handle,i=>{
            if(i==0){Halt();Dismiss();return;}
            if(modal==null&&!recording&&hotkeys.Safe)Toggle(i,240);
        });
        var failures=new System.Collections.Generic.List<string>();
        if(!hotkeys.Safe)failures.Add("F8 indisponível. A execução está bloqueada até que o Windows permita registrar a parada. Verifique conflitos e reabra o MOTIO.");
        for(int i=0;i<3;i++)if(!hotkeys.Bind(i,cfg.Shortcuts[i]))failures.Add("Atalho indisponível: "+cfg.Shortcuts[i]+".");
        #if DIAGNOSTIC
        Console.WriteLine("Atalhos: "+string.Join(" ",failures));
        #else
        if(failures.Count>0)Dispatcher.BeginInvoke(new Action(()=>Info(string.Join(Environment.NewLine,failures))));
        #endif
    }
    void Listen(Action<string> accept){
        var label=LabelOf("Pressione uma tecla ou uma combinação.");
        Modal("Capturar tecla",Col(label,Note("Para usar um modificador sozinho, pressione e solte. Para Esc, use a lista."),Btn("Cancelar",Dismiss)));
        string modifier="";
        modal.PreviewKeyDown+=(s,e)=>{
            var k=e.Key==Key.System?e.SystemKey:e.Key;
            if(k==Key.Escape||e.IsRepeat)return;
            int vk=Chord.Normal(KeyInterop.VirtualKeyFromKey(k));e.Handled=true;
            if(vk>=16&&vk<=18){modifier=Chord.Label(vk);label.Text=modifier+" + …";return;}
            var mods=Keyboard.Modifiers;
            var name=Chord.Text(vk,mods.HasFlag(ModifierKeys.Control),mods.HasFlag(ModifierKeys.Shift),mods.HasFlag(ModifierKeys.Alt));
            Dismiss();accept(name);
        };
        modal.PreviewKeyUp+=(s,e)=>{if(modal!=null && modifier!=""){Dismiss();accept(modifier);}};
    }
    partial void EditShortcut(int index){
        if(current!=0||recording){Info("Pare a execução antes de trocar um atalho.");return;}
        Listen(s=>{
            string prev=cfg.Shortcuts[index];
            try{
                for(int j=0;j<3;j++)if(j!=index&&Chord.Id(cfg.Shortcuts[j])==Chord.Id(s))throw new ArgumentException("Esse atalho já está em uso.");
                if(!hotkeys.Bind(index,s))throw new ArgumentException("Atalho reservado pelo sistema ou por outro programa.");
                cfg.Shortcuts[index]=s;Persist();
            }catch(Exception ex){hotkeys.Bind(index,prev);Info(ex.Message);}
            Draw();
        });
    }
    partial void CheckKeys(Plan p){
        if(hotkeys==null||!hotkeys.Safe)throw new InvalidOperationException("F8 não está disponível. Libere F8 e reabra o MOTIO.");
        foreach(var s in p.Steps)if(s.Mouse<0)Chord.Validate(s.Key,cfg.Shortcuts);
    }
    partial void KeyboardFields(StackPanel p,Options o){
        var a=o.Action;Put(p,LabelOf("Tecla ou combinação"));
        Put(p,Split(Field(a.Key,x=>a.Key=x),MenuButton("Escolher",keys,i=>a.Key=keys[i]),Btn("Capturar",()=>Listen(k=>{a.Key=k;Draw();}))));
        Put(p,Note("Digite, por exemplo, R, Ctrl + C ou Shift + Tab."));
        IntervalFields(p,o);
        Put(p,LabelOf("Duração do pressionamento (ms)"));
        Put(p,Num(a.Hold,0,60000,n=>a.Hold=n));
        RepeatFields(p,o);
    }
 }
}
