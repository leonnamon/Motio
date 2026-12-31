using System;
using System.Linq;
using System.Threading;
namespace Motio {
 static partial class Tests {
    static partial void Extra();
    static partial void More(){
        Check(Chord.Read("Ctrl + Shift + A").SequenceEqual(new[]{17,16,65})&&Chord.Read("7")[0]==55&&Chord.Read("Espaço")[0]==32,"combinações e dígitos");
        bool conflict=false;
        try{Chord.Validate("F8",new Preferences().Shortcuts);}catch(ArgumentException){conflict=true;}
        Check(conflict,"F8 protegido");
        var f=new Fake();var e=new Engine(f);var o=new Options{Interval=4000,Action=new Step{Key="R",Hold=3000}};
        e.Start(Plan.Make(2,"Teclado",o));Thread.Sleep(60);e.Pause(true);Thread.Sleep(55);
        Check(!f.held&&f.up==1,"soltar a tecla durante a pausa");e.Stop();e.Join();Check(!e.Busy,"parar durante pausa");
        e.Start(Plan.Make(2,"Teclado",o),3000);e.Stop();e.Join();Check(e.Hits==0,"cancelar antes do início");
        Extra();
    }
 }
}
