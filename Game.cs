using WL;
using WLO;
using WLO.Vector;
using WoowzEngine;

namespace LithiumUniverse;

public static class Game{
    public static int Main(string[] Args){
        WE.Initialize(new ProjectMetadata("Lithium Universe", null, "Woowz11"));

        Window.OnCreate += window1 => {
            Logger.Info("СОЗДАНО ОКНО " + window1);
        };

        Window.OnDestroy += window1 => {
            Logger.Info("УНИЧТОЖЕНО ОКНО " + window1);
        };

        WL.Core.OnTerminate += () => {
            Logger.Info("1");
        };
        
        WL.Core.OnTerminate += () => {
            Logger.Info("2");
        };
        
        WL.Core.OnTerminate += () => {
            Logger.Info("3");
        };
        
        WindowClass testclass = new WindowClass("WOOWZLIB_TEST",
            (window1, message, wp, lp) => {
                if(message == Native.Raw.Windows.WM_PAINT){
                    Native.Raw.Windows.PAINTSTRUCT PS;
                    IntPtr HDC = Native.Raw.Windows.BeginPaint(window1.Handle, out PS);

                    int RED = 0X0000FF;
                    IntPtr Brush = Native.Raw.Windows.CreateSolidBrush(RED);
                    Native.Raw.Windows.FillRect(HDC, ref PS.rcPaint, Brush);

                    Native.Raw.Windows.DeleteObject(Brush);

                    Native.Raw.Windows.EndPaint(window1.Handle, ref PS);
                    
                    return IntPtr.Zero;
                }

                return null;
            });
        
        Window window = new Window(testclass);
        window.OnTitleChange += (window1, s) => {
            return s + " SEX PRO";
        };

        Native.Raw.Windows.ShowWindow(window.Handle, 1);

        window.Title = "hello";

        int i = 0;
        while(window.Alive){
            window.Title = (i++).ToString();
            
            Window.UpdateWindows();
        }
        
        return 0;
    }
}