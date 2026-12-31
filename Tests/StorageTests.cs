using System;
using System.IO;
namespace Motio {
 static partial class Tests {
    static partial void Storage(){
        string p=Path.Combine(Path.GetTempPath(),"Motio-"+Guid.NewGuid()+".xml");
        try{
            var a=new Preferences{Theme=1,Welcome=false};
            a.Macros.Add(new Macro{Name="Exemplo",Steps={new Step{Key="R"}}});
            a.History.Add(new Entry{Count=4,State="Pausada",When=DateTime.Now});Store.Save(a,p);
            var b=Store.Load(p);
            Check(b.Theme==1&&!b.Welcome&&b.Macros.Count==1&&b.Macros[0].Steps[0].Key=="R"&&b.History[0].Count==4&&b.Shortcuts.Length==3,"persistência após reabrir");
            b.History.Clear();Store.Save(b,p);Check(Store.Load(p).History.Count==0,"limpeza e substituição atômica");
        }finally{if(File.Exists(p))File.Delete(p);}
    }
 }
}
