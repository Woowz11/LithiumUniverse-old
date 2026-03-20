using WL;
using WLO;
using WoowzEngine;

namespace LithiumUniverse;

public static class Game{
    public static int Main(string[] Args){
        WE.Initialize(new ProjectMetadata("Lithium Universe", null, "Woowz11"));

        void test(){
            Logger.Info("hello INFO");
        
            Logger.Warn("hello WARN");
        
            Logger.Debug("hello DEBUG");
        
            Logger.Custom(128, "nia", "hello CUSTOM");
        }
        
        test();

        WL.Core.OnPrint += (b, o, s) => {
            if(b == (byte)MessageStatus.Debug){ return null; }

            return (b, o, s);
        };
        
        test();

        WL.Core.Output = (b, o, s) => {
            Console.WriteLine(b + " : " + WL.__Base.Other.ToString(o) + " : " + s);
        };
        
        test();

        return 0;
    }
}