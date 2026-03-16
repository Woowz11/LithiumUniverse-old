using WLO;
using WoowzEngine;

namespace LithiumUniverse;

public class Program{
    public static int Main(string[] Args){
        try{
            WL.WoowzLib.Start(new WoowzLibInfo(
                Name: "Lithium Universe",
                Version: 0,
                Engine: "Lithium Universe Engine & WoowzLib",
                EngineVersion: 0,
                Author: "Woowz11",
                License: "Soon..."
            ));
            
            Class1.test();
            
        }catch(Exception e){
            Logger.Fatal("Произошла фатальная ошибка внутри Lithium Universe!", e);
            return 1;
        }

        return 0;
    }
}