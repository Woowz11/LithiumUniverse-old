using WoowzEngine;

namespace LithiumUniverse;

public static class Game{
    public static int Main(string[] Args){
        try{
            WE.Start("LithiumUniverse");

            WE.CreateMainWindow();
            
            WE.CreateCycle(MainEvents.Update, MainEvents.Render);
            
        }catch(Exception e){
            Logger.Fatal("Произошла фатальная ошибка внутри LithiumUniverse!", e);
            return 1;
        }

        return 0;
    }

    public static int UpdateFPS = 0;
    public static int RenderFPS = 0;
}