using WLO;
using WoowzEngine;

namespace LithiumUniverse;

public static class MainEvents{
    private static double __UpdateTimerFPS = 0;
    private static double __RenderTimerFPS = 0;
    
    /// <summary>
    /// Обновляет игру
    /// </summary>
    public static void Update(TickData TD){
        try{
            __UpdateTimerFPS += TD.DeltaTimeS;
            if(__UpdateTimerFPS > 0.5f){ __UpdateTimerFPS = 0; Game.UpdateFPS = (int)TD.FPS; }
        }catch(Exception e){
            Logger.Error("Произошла ошибка при обновлении игры!", e);
        }
    }

    /// <summary>
    /// Рендерит игру
    /// </summary>
    public static void Render(TickData TD){
        try{
            __RenderTimerFPS += TD.DeltaTimeS;
            if(__RenderTimerFPS > 0.5f){ __RenderTimerFPS = 0; Game.RenderFPS = (int)TD.FPS; }
            
            if(WE.MainWindow.Alive){ WE.MainWindow.Render();
                WE.MainWindow.Title = WL.WoowzLib.ProjectInfo.Name + " (" + Game.UpdateFPS + "|" + Game.RenderFPS + ")";

                //WE.MainWindow.Transparent = (byte)(WL.Math.DSin(TD.Tick * 0.01f) * 255);
            }
        }catch(Exception e){
            Logger.Error("Произошла ошибка при рендере игры!", e);
        }
    }
}