using WL;
using WLO;
using WoowzEngine;

namespace LithiumUniverse;

public static class Game{
    public static int Main(string[] Args){
        WE.Initialize(new ProjectMetadata("Lithium Universe", null, "Woowz11"));

        WL.Logger.StatusInfo[64] = new StatusInfo{ Symbol = '+' };
        
        void test(){
            Logger.Info("hello INFO");
        
            Logger.Warn("hello WARN");
            
            Logger.Error("hello ERROR");
            
            Logger.Fatal("hello FATAL");
        
            Logger.Debug("hello DEBUG");
        
            Logger.Custom(64, "nia", "hello CUSTOM 64");
            
            Logger.Custom(128, "nia", "hello CUSTOM 128");
            
            Logger.Info("multiline\nmultiline\nmultiline\nmultiline\nmultiline");
            
            Console.WriteLine("hello from consoles");
            
            Console.Write("test");
            Console.Write("test");
            Console.Write("test");
            Console.Write("test");
            Console.Write("\n");
        }
        
        test();

        WL.Core.OnClose += reason => { Logger.Info(reason); };

        //throw new Exception();
        
        //while(true){}
        
        //WL.__Base.Terminate();
        
        test();

        return 0;
    }
}