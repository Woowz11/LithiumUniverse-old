using WL;
using WLO;
using WLO.Vector;
using WoowzEngine;

namespace LithiumUniverse;

public static class Game{
    public static int Main(string[] Args){
        WE.Initialize(new ProjectMetadata("Lithium Universe", null, "Woowz11"));
        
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

        window.OnVisible += (window1, b) => {
            Logger.Info("ОКНО ВИДИМОЕ? " + b);
        };

        window.Visible = true;
        
        int i = 0;
        while(window.Alive){
            i++;

            float t = i / 1000000f;
            //window.Position = new Vector2I((int)((MathF.Sin(t) + 1) * 0.5f * 800), (int)((MathF.Cos(t) + 1) * 0.5f * 800));

            //window.Size = new Vector2UI((uint)((MathF.Sin(t) + 1) * 0.5f * 800 + 120), 600);
            
            window.Title = "Title " + window.Size.ToSizeString() + " | " + window.ClientSize.ToSizeString() + " | " + window.Position.ToPositionString() + " | " + window.ClientPosition.ToPositionString();
            
            Window.UpdateWindows();
        }
        
        return 0;
    }
}