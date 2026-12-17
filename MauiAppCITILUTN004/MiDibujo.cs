using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAppCITILUTN004
{
    public class MiDibujo : IDrawable
    {
        public void Draw(ICanvas canvas, RectF rect)
        {
            canvas.StrokeColor = Colors.DarkBlue;   // color de borde
            canvas.StrokeSize = 10;                  // grosor

            canvas.FillColor = Colors.Aquamarine;   // coloor de relleno
            canvas.DrawRectangle(10, 10, 100, 50);

            canvas.FillColor = Colors.Azure;
            canvas.DrawEllipse(130, 10, 100, 60);

            canvas.FontColor = Colors.Purple;
            canvas.FontSize = 20;
            canvas.Font = new Microsoft.Maui.Graphics.Font("Arial", 400, FontStyleType.Italic);
            canvas.DrawString(
                "Hola amigos UTN !!", 
                60, 60, 450, 100, 
                HorizontalAlignment.Left, 
                VerticalAlignment.Center
            );
        }
    }
}
