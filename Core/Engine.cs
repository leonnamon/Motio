using System;
using System.Diagnostics;
using System.Threading;
using System.Collections.Generic;
using System.Linq;

namespace Motio {
 public class Step {
    public string Key="";
    public int Mouse=-1, X,Y, Hold, Delay=100;
    public bool Fixed;
    public Step Copy(){return (Step)MemberwiseClone();}
    public override string ToString(){return Mouse<0?Key:Buttons[Mouse]+(Fixed?"   ("+X+", "+Y+")":"   · cursor");}
    public static readonly string[] Buttons={"Esquerdo","Direito","Meio","Lateral 1","Lateral 2"};
 }
 public class Options {
    public Step Action=new Step();
    public bool Double;
    public int Interval=100, Unit, Mode, Count=10, Seconds=30;
    public int Ms {get{return checked(Interval*(Unit==0?1:Unit==1?1000:60000));}}
 }
 public class Plan {
    public string Name;
    public int Kind, Limit, Gap;
    public long Until;
    public List<Step> Steps=new List<Step>();
    public static Plan Make(int kind,string name,Options o,List<Step> macro=null){
        if(o.Mode<0||o.Mode>2 || (o.Mode==1 && (o.Count<1 || o.Count>1000000)) ||
          (o.Mode==2 && (o.Seconds<1||o.Seconds>86400)))throw new ArgumentException("Confira a quantidade ou a duração.");
        var p=new Plan{Kind=kind,Name=name,Limit=o.Mode==1?o.Count:0,Until=o.Mode==2?o.Seconds*1000L:0};
        if(o.Interval<0||o.Interval>86400000||o.Ms>86400000 || o.Ms<(kind==3?0:10))
            throw new ArgumentException("Use um intervalo de 10 ms a 24 h.");
        if(kind==3){
            if(macro==null||macro.Count==0)throw new ArgumentException("Grave ou adicione uma ação antes de reproduzir.");
            p.Gap=o.Ms;p.Steps=macro.Select(s=>s.Copy()).ToList();
        }else{
            var a=o.Action.Copy();a.Delay=o.Ms;
            if(kind==1 && o.Double){
                a.Delay=40;p.Steps.Add(a.Copy());a.Delay=o.Ms;
            }
            p.Steps.Add(a);
        }
        foreach(var s in p.Steps){
            if(s.Mouse < -1 || s.Mouse>4 || s.Hold<0 || s.Hold>60000 ||s.Delay<0||s.Delay>86400000)
                throw new ArgumentException("Confira botão, duração e intervalo de cada ação.");
            if(kind==2 && s.Hold>=s.Delay) throw new ArgumentException("A duração da tecla deve ser menor que o intervalo.");
        }
        return p;
    }
 }
 interface IOutput {
    void Down(Step s);
    void Release();
 }
 // Todos os envios pertencem a um único thread. A interface só solicita transições.
 sealed class Engine {
    readonly IOutput output;
    readonly AutoResetEvent signal=new AutoResetEvent(false);
    readonly Stopwatch clock=new Stopwatch();
    readonly object gate=new object();
    Thread worker;
    volatile bool cancel,paused;
    public volatile bool Busy;
    public bool Paused{get{return paused && Busy;}}
    public long Elapsed{get{lock(gate)return clock.ElapsedMilliseconds;}}
    public int Hits,Clicks;
    public Plan Job;
    public string Result;
    public static int Combo(int n){return n>=100?20:n>=50?10:n>=25?5:n>=10?2:1;}
    public Engine(IOutput sink){output=sink;}
    public void Start(Plan job,int prep=0){
        if(Busy)throw new InvalidOperationException("Pare a automação atual primeiro.");
        Job=job; Hits=Clicks=0; Result=null;cancel=paused=false;clock.Reset();Busy=true;
        worker=new Thread(()=>Run(prep)){IsBackground=true,Name="Motio runner"};worker.Start();
    }
    public void Pause(bool value){lock(gate){if(!Busy)return;paused=value;if(value)clock.Stop();}signal.Set();}
    public void Stop(){cancel=true;signal.Set();}
    public void Join(){if(worker!=null)worker.Join(1500);}
    bool Ready(long deadline){
        while(!cancel){
            if(paused){signal.WaitOne();continue;}
            lock(gate){if(paused)continue;clock.Start();}
            long now=Elapsed;
            if(Job.Until>0 && now>=Job.Until)return false;
            long left=deadline-now;
            if(left<=0){if(paused)continue;return !cancel;}
            if(Job.Until>0)left=Math.Min(left,Job.Until-now);
            signal.WaitOne((int)Math.Min(left,1000));
        }
        return false;
    }
    void Run(int prep){
        try{
            var wait=Stopwatch.StartNew();
            while(!cancel && wait.ElapsedMilliseconds<prep)signal.WaitOne(Math.Max(1,prep-(int)wait.ElapsedMilliseconds));
            long next=0;
            for(int cycle=0;Job.Limit==0||cycle<Job.Limit;cycle++){
                foreach(var step in Job.Steps){
                    if(!Ready(next))return;
                    long start=Elapsed;
                    try {
                        if(cancel)return;
                        output.Down(step);
                        if(step.Mouse>=0)Interlocked.Increment(ref Clicks);
                        Interlocked.Increment(ref Hits);
                        long end=start+step.Hold;
                        if(Job.Until>0)end=Math.Min(end,Job.Until);
                        while(!cancel&&!paused && Elapsed<end)signal.WaitOne((int)Math.Max(1,end-Elapsed));
                    }finally{output.Release();}
                    next=start+Math.Max(10,step.Delay);
                }
                next+=Job.Gap;
            }
        }catch(Exception ex){Result=ex.Message;}
        finally{
            lock(gate){clock.Stop();}
            if(Result==null)Result=cancel?"Interrompida":"Concluída";
            Busy=false;
        }
    }
 }
}
