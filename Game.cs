using WL;
using WLO;
using WoowzEngine;

namespace LithiumUniverse;

public static class Game{
    public static int Main(string[] Args){
        WE.Initialize(new ProjectMetadata("Lithium Universe", null, "Woowz11"));

        Window.OnCreate += window1 => {
            Logger.Info("СОЗДАНО ОКНО " + window1);
        };
        
        WindowClass testclass = new WindowClass("WOOWZLIB_TEST");

        Window window = new Window(testclass);

        Native.Raw.Windows.ShowWindow(window.Handle, 1);
        
        while(true){
            Window.UpdateWindows();
        }
        
        return 0;
    }
}