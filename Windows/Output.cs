using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;
namespace Motio {
 sealed partial class Output:IOutput {
    [StructLayout(LayoutKind.Sequential)] struct MouseData { public int x,y; public uint data,flags,time; public UIntPtr extra; }
    [StructLayout(LayoutKind.Sequential)] struct KeyData { public ushort vk,scan;public uint flags,time;public UIntPtr extra; }
    [StructLayout(LayoutKind.Explicit)] struct Value {[FieldOffset(0)] public MouseData mouse;[FieldOffset(0)] public KeyData key;}
    [StructLayout(LayoutKind.Sequential)] struct Input {public uint type;public Value value;}
    [DllImport("user32.dll")]static extern uint SendInput(uint n,ref Input e,int size);
    [DllImport("user32.dll")]static extern bool SetCursorPos(int x,int y);
    #if TEST
    internal static System.Action<uint,uint,uint> Observe;
    #endif
    static void Emit(Input e){
        #if TEST
        if(Observe!=null){Observe(e.type,e.type==1?e.value.key.vk:e.value.mouse.data,e.type==1?e.value.key.flags:e.value.mouse.flags);return;}
        throw new InvalidOperationException("Testes não podem enviar entradas ao sistema.");
        #else
        if(SendInput(1,ref e,Marshal.SizeOf(typeof(Input)))!=1)throw new InvalidOperationException("Entrada bloqueada pelo Windows ou pelo aplicativo.");
        #endif
    }
    static void Click(int button,bool up){
        var e=new Input();
        e.value.mouse.flags=button<3?(uint)((up?4:2)<<(button*2)):(up?256u:128u);
        if(button>2)e.value.mouse.data=(uint)(button-2);
        Emit(e);
    }
    int held=-1;
    public void Down(Step step){
        if(step.Mouse<0){TypeStep(step);return;}
        if(step.Fixed && (!SystemInformation.VirtualScreen.Contains(step.X,step.Y)||!SetCursorPos(step.X,step.Y)))
            throw new InvalidOperationException("Posição fora da tela.");
        Click(step.Mouse,false); held=step.Mouse;
    }
    partial void TypeStep(Step s);
    partial void ReleaseKeys();
    public void Release(){if(held>=0){int b=held;held=-1;Click(b,true);} ReleaseKeys();}
 }
}
