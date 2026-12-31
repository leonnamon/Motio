using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
namespace Motio {
 static class Store {
    public static readonly string PathName=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Motio","perfil.xml");
    static XmlSerializer serializer=new XmlSerializer(typeof(Preferences));
    public static Preferences Load(string path){
        if(!File.Exists(path))return new Preferences();
        using(var r=XmlReader.Create(path,new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=64000000})){
            var state=(Preferences)serializer.Deserialize(r);
            if(state.Shortcuts==null||state.Shortcuts.Length!=3||state.Click.Action.Mouse<0||state.Click.Action.Mouse>4)throw new InvalidDataException();
            foreach(var hotkey in state.Shortcuts)Chord.Read(hotkey);
            return state;
        }
    }
    public static void Save(Preferences data,string path){
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        string temp=path+".tmp";
        using(var f=new FileStream(temp,FileMode.Create,FileAccess.Write,FileShare.None))serializer.Serialize(f,data);
        if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path);
    }
 }
}
