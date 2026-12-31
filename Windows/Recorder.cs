using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Windows.Interop;
using System.Windows.Forms;

namespace Motio {
 // Registro temporário e explícito. Ignora eventos fora da janela escolhida.
 sealed class Recorder:IDisposable {
    [StructLayout(LayoutKind.Sequential)] struct Device { public ushort page,usage;public uint flags;public IntPtr hwnd; }
    [StructLayout(LayoutKind.Sequential)] struct Header {public uint type,size;public IntPtr device,param;}
    [DllImport("user32.dll")] static extern bool RegisterRawInputDevices(Device[] d,uint n,uint size);
    [DllImport("user32.dll")] static extern uint GetRawInputData(IntPtr raw,uint command,IntPtr data,ref uint size,uint header);
    [DllImport("user32.dll")] internal static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out uint pid);
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
    static bool Down(int k){return GetAsyncKeyState(k)<0;}
    readonly Stopwatch watch=new Stopwatch();
    readonly HwndSource source;
    readonly List<Step> timeline;
    readonly string[] shortcuts;
    readonly Dictionary<int,Tuple<Step,long>> pending=new Dictionary<int,Tuple<Step,long>>();
    readonly IntPtr target;
    long last=-1;
    public bool Active {get{return GetForegroundWindow()==target;}}
    bool Register(bool enable){
        var devices=new Device[2];
        for(int i=0;i<2;i++)devices[i]=new Device{page=1,usage=(ushort)(i==0?2:6),flags=enable?256u:1u,hwnd=enable?source.Handle:IntPtr.Zero};
        return RegisterRawInputDevices(devices,2,(uint)Marshal.SizeOf(typeof(Device)));
    }
    public Recorder(IntPtr h,List<Step> list,string[] reserved){
        source=HwndSource.FromHwnd(h);timeline=list;shortcuts=reserved;target=GetForegroundWindow();
        uint pid;GetWindowThreadProcessId(target,out pid);
        if(target==IntPtr.Zero||pid==0||pid==Process.GetCurrentProcess().Id)throw new InvalidOperationException("Selecione outra janela durante a contagem.");
        if(!Register(true))throw new InvalidOperationException("O Windows não autorizou a captura.");
        source.AddHook(Input);watch.Start();
    }
    void Add(Step step){
        long t=watch.ElapsedMilliseconds;
        if(timeline.Count>0 && last>=0)timeline[timeline.Count-1].Delay=(int)Math.Min(86400000,Math.Max(10,t-last));
        timeline.Add(step);last=t;
    }
    IntPtr Input(IntPtr h,int msg,IntPtr p,IntPtr raw,ref bool handled){
        if(msg!=255||!Active||timeline.Count>=5000)return IntPtr.Zero;
        uint header=(uint)Marshal.SizeOf(typeof(Header)),len=0;
        if(GetRawInputData(raw,0x10000003,IntPtr.Zero,ref len,header)!=0 || len<header+12||len>4096)return IntPtr.Zero;
        var data=Marshal.AllocHGlobal((int)len);
        try{
            if(GetRawInputData(raw,0x10000003,data,ref len,header)!=len)return IntPtr.Zero;
            int type=Marshal.ReadInt32(data);int offset=(int)header;
            if(type==0){
                int buttons=Marshal.ReadInt16(data,offset+4);
                for(int n=0;n<5;n++)if((buttons&(1<<(2*n)))!=0){
                    var pt=Cursor.Position;
                    Add(new Step{Fixed=true,Mouse=n,X=pt.X,Y=pt.Y});
                }
            }else if(type==1){
                int k=Chord.Normal((ushort)Marshal.ReadInt16(data,offset+6));
                bool up=(Marshal.ReadInt16(data,offset+2)&1)!=0;
                if(k<8||k>=255||k>=16&&k<=18||k==119||k==91||k==92)return IntPtr.Zero;
                if(up){
                    Tuple<Step,long> pair;
                    if(pending.TryGetValue(k,out pair)){
                        pair.Item1.Hold=(int)Math.Min(60000,watch.ElapsedMilliseconds-pair.Item2);
                        pending.Remove(k);
                    }
                }else if(!pending.ContainsKey(k)){
                    var step=new Step{Key=Chord.Text(k,Down(17),Down(16),Down(18)),Hold=24};
                    try{Chord.Validate(step.Key,shortcuts);}catch(ArgumentException){return IntPtr.Zero;}
                    Add(step);pending[k]=Tuple.Create(step,watch.ElapsedMilliseconds);
                }
            }
        }finally{Marshal.FreeHGlobal(data);}
        return IntPtr.Zero;
    }
    public void Dispose(){source.RemoveHook(Input);Register(false);watch.Stop();pending.Clear();}
 }
}
