using System;
using System.Collections.Generic;
using System.Threading;
namespace Motio {
 static partial class Tests {
    static partial void Storage();
    static partial void Extra(){
        var seq=new List<Step>{new Step{Key="Shift + Tab",Delay=22},new Step{Mouse=1,Fixed=true,X=-75,Y=400,Delay=25}};
        var plan=Plan.Make(3,"Ensaio",new Options{Mode=1,Count=2,Interval=30},seq);seq[0].Key="V";
        var f=new Fake();var e=new Engine(f);e.Start(plan);e.Join();
        Check(plan.Steps[0].Key=="Shift + Tab" && e.Clicks==2&&e.Hits==4&&e.Elapsed>=97,"sequência imutável, intervalos e ciclos");
        e.Start(Plan.Make(3,"Ensaio",new Options{Mode=0,Interval=0},seq));Thread.Sleep(80);e.Stop();e.Join();
        Check(!e.Busy&&e.Hits>=2,"parar macro infinita");
        var timed=Plan.Make(1,"Temporizado",new Options{Mode=2,Seconds=1,Interval=5000,Action=new Step{Mouse=1}});
        e.Start(timed);e.Join();Check(e.Hits==1&&e.Elapsed>=1000&&!e.Busy,"duração menor que o intervalo");
        Storage();
    }
 }
}
