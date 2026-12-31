using System;
using System.Threading;
namespace Motio {
 static partial class Tests {
    sealed class Fake:IOutput {
        public volatile bool held;
        public int down,up;
        public void Down(Step step){held=true;down++;}
        public void Release(){held=false;up++;}
    }
    static partial void More();
    static partial void EngineTests(){
        var o=new Options{Mode=1,Count=3,Interval=15,Double=true,Action=new Step{Mouse=4}};
        var f=new Fake();var e=new Engine(f);e.Start(Plan.Make(1,"Click",o));e.Join();
        Check(e.Result=="Concluída" && e.Clicks==6 && f.down==f.up,"3 pares de cliques");
        o.Mode=0; o.Double=false;
        e.Start(Plan.Make(1,"Click",o));Thread.Sleep(110);e.Pause(true);Thread.Sleep(30);
        int n=e.Hits;Thread.Sleep(70);Check(n>0&&e.Hits==n,"pausa");
        e.Pause(false);Thread.Sleep(100);e.Stop();e.Join();
        Check(e.Hits>n&&!e.Busy&&e.Result=="Interrompida","retomada e parada");
        o.Interval=3;bool rejected=false;try{Plan.Make(1,"Click",o);}catch(ArgumentException){rejected=true;}
        Check(rejected && Engine.Combo(25)==5 && Engine.Combo(100)==20,"limites e combo");
        More();
    }
 }
}
