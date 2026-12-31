using System;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using System.Windows.Forms;

namespace Motio {
 static class Chord {
    static readonly Dictionary<string,int> names=new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase){
        {"Ctrl",17},{"Control",17},{"Alt",18},{"Shift",16},{"Espaço",32},{"Enter",13},{"Esc",27},{"Backspace",8},
        {"Esquerda",37},{"Direita",39},{"Cima",38},{"Baixo",40},{"Del",46}
    };
    public static int Normal(int v){return v==160||v==161?16:v==162||v==163?17:v==164||v==165?18:v;}
    public static string Label(int vk){
        if(vk>=48 && vk<=57)return ((char)vk).ToString();
        foreach(var p in names)if(p.Value==vk)return p.Key;
        return ((Keys)vk).ToString();
    }
    public static int[] Read(string chord){
        var keys=new List<int>();
        foreach(string token in chord.Split('+')){
            string t=token.Trim();int n;Keys k;
            if(t.Length==1&&t[0]>='0'&&t[0]<='9')n=t[0];
            else if(!names.TryGetValue(t,out n)){
                if(t.Length==0||!char.IsLetter(t[0])||t.Contains(",")||!Enum.TryParse<Keys>(t,true,out k)||!Enum.IsDefined(typeof(Keys),k))throw new ArgumentException("Tecla inválida. Exemplo: Ctrl + A.");
                n=Normal((int)k);
            }
            if(n<8||n>254||n==91||n==92||keys.Contains(n)||keys.Any(x=>x<16||x>18))throw new ArgumentException("Use modificadores antes de uma única tecla.");
            keys.Add(n);
        }
        if(keys.Count==0)throw new ArgumentException("Escolha uma tecla.");
        return keys.ToArray();
    }
    public static string Text(int vk,bool ctrl,bool shift,bool alt){
        vk=Normal(vk);
        return (ctrl&&vk!=17?"Ctrl + ":"")+(shift&&vk!=16?"Shift + ":"")+(alt&&vk!=18?"Alt + ":"")+Label(vk);
    }
    public static uint Mod(int[] a){return (uint)((a.Contains(17)?2:0)|(a.Contains(16)?4:0)|(a.Contains(18)?1:0));}
    public static int Id(string s){var a=Read(s);return (int)Mod(a)*256+a.Last();}
    public static void Validate(string s,string[] shortcuts){
        var a=Read(s);
        if(a.Contains(119)||shortcuts.Any(h=>Id(s)==Id(h)))throw new ArgumentException("A tecla coincide com um atalho do MOTIO. Altere o atalho primeiro.");
    }
 }
 sealed partial class Output {
    [DllImport("user32.dll")] static extern uint MapVirtualKey(uint code,uint mode);
    readonly Stack<int> heldKeys=new Stack<int>();
    void SendKey(int v,bool up){
        var e=new Input{type=1}; e.value.key.vk=(ushort)v;e.value.key.scan=(ushort)MapVirtualKey((uint)v,0);
        bool ext=v>=33&&v<=40||v==45||v==46||v==111;
        e.value.key.flags=(up?2u:0u)|(ext?1u:0u);Emit(e);
    }
    partial void TypeStep(Step s){
        foreach(var k in Chord.Read(s.Key)){SendKey(k,false);heldKeys.Push(k);}
    }
    partial void ReleaseKeys(){
        Exception failure=null;
        while(heldKeys.Count>0){try{SendKey(heldKeys.Pop(),true);}catch(Exception e){failure=e;}}
        if(failure!=null)throw failure;
    }
 }
 sealed class Hotkeys:IDisposable {
    [DllImport("user32.dll",SetLastError=true)] static extern bool RegisterHotKey(IntPtr window,int id,uint mods,uint code);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr window,int id);
    readonly HwndSource source;
    readonly Action<int> handle;
    public bool Safe;
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
    public static bool Emergency(){return GetAsyncKeyState(119)<0;}
    public Hotkeys(IntPtr hwnd,Action<int> handler){
        source=HwndSource.FromHwnd(hwnd);handle=handler;source.AddHook(Message);
        Safe=RegisterHotKey(hwnd,400,0x4000,119);
    }
    IntPtr Message(IntPtr hwnd,int msg,IntPtr p,IntPtr l,ref bool handled){
        if(msg==0x312&&p.ToInt32()>=400&&p.ToInt32()<=403){handled=true;handle(p.ToInt32()-400);}
        return IntPtr.Zero;
    }
    public bool Bind(int index,string s){
        var a=Chord.Read(s);int key=a.Last();
        if(key>=16&&key<=18||key==119||key==123||key==27)throw new ArgumentException("F8, F12, Esc e modificadores isolados não estão disponíveis como atalhos.");
        UnregisterHotKey(source.Handle,401+index);
        return RegisterHotKey(source.Handle,401+index,Chord.Mod(a)|0x4000,(uint)key);
    }
    public void Dispose(){for(int n=0;n<=3;n++)UnregisterHotKey(source.Handle,400+n);source.RemoveHook(Message);}
 }
}
