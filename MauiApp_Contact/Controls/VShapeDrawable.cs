using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Graphics;

namespace MauiApp_Contact.Drawables // Make sure this matches your project structure
{
    public class VShapeDrawable : IDrawable
    {
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            canvas.FillColor = Color.FromArgb("#8FCCE1");

            PathF path = new PathF();
            path.MoveTo(0, 0);                              // Top-left
            path.LineTo(dirtyRect.Width, 0);                // Top-right
            path.LineTo(dirtyRect.Width, dirtyRect.Height - 50);  // Bottom-right
            path.LineTo(dirtyRect.Width / 2, dirtyRect.Height);   // Bottom center (V)
            path.LineTo(0, dirtyRect.Height - 50);          // Bottom-left
            path.Close();

            canvas.FillPath(path);
        }
    }
}