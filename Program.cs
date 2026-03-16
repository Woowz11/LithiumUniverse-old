using WLO;
using WoowzEngine;

namespace LithiumUniverse;

public class Program{
    public static int Main(string[] Args){
        try{
            WE.Start("LithiumUniverse");
            
            WE.CreateCycle(TD => {
                    Logger.Info(TD.FPS);
            },
            TD => {
                
            });
            
        }catch(Exception e){
            Logger.Fatal("Произошла фатальная ошибка внутри Lithium Universe!", e);
            return 1;
        }

        return 0;
    }
}