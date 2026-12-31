using System;
using System.Collections.Generic;
namespace Motio {
 public class Macro {
    public string Name;
    public List<Step> Steps=new List<Step>();
 }
 public class Entry {
    public string Name,State;
    public DateTime When;
    public int Type,Count,Clicks;
    public long Duration;
 }
 public class Preferences {
    public List<Entry> History=new List<Entry>();
    public List<Macro> Macros=new List<Macro>();
    public Options Click=new Options{Action=new Step{Mouse=0}}, Keys=new Options{Action=new Step{Key="R",Hold=32}}, Play=new Options{Mode=1,Count=1,Interval=250};
    public int Theme, Motion=2;
    public bool Welcome=true, Tray=true, Confirm=true, Notify=true, Minimized, Stats=true;
    public string[] Shortcuts={"F6","F7","F9"};
 }
}
